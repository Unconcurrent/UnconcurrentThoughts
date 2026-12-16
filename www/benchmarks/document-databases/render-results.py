import json,re
from pathlib import Path
import argparse
from report_reduction import main_medians,file_medians,public_block,best_variant
parser=argparse.ArgumentParser()
parser.add_argument('--release',type=Path,help='Prefix of the SoloDB 1.4 release comparison runs; writes only its reports and article include')
parser.add_argument('--environment',type=Path,help='Measured environment facts for the release comparison')
parser.add_argument('--runs',type=Path,help='Prefix used in /tmp, for example /tmp/document')
parser.add_argument('--file-runs',type=Path,help='Prefix of file-only forward/reverse runs, for example /tmp/document-files')
parser.add_argument('--output',type=Path,default=None)
args=parser.parse_args()
root=Path(__file__).resolve().parent
evidence=root/'evidence'
published=root/'published-reports'
engines=['solo','lite','mongo'];data={}


if args.release:
 from render_release import render_release
 render_release(root,args.release,args.file_runs,args.environment,args.output)
 raise SystemExit(0)

evidence.mkdir(exist_ok=True)
published.mkdir(exist_ok=True)

for engine in engines:
 if args.runs:
  blocks=[json.loads(Path(f'{args.runs}-{direction}-{engine}/results.json').read_text()) for direction in ['forward','reverse']]
 else:
  blocks=json.loads((evidence/f'{engine}.json').read_text())['blocks']
 data[engine]=main_medians(blocks)
 (evidence/f'{engine}.json').write_text(json.dumps({'blocks':blocks,'mediansMs':data[engine]},indent=2))
 public_text=json.dumps({'blocks':[public_block(engine,block) for block in blocks],
                         'mediansMs':data[engine]},indent=2)+'\n'
 forbidden=('/home/','/wrk/','/Users/','mongodb://','"lsid"','"$clusterTime"',
            '"$binary"','"$db"','"nss"','"namespace"','"serverInfo"')
 if any(marker in public_text for marker in forbidden) or re.search(r'[\w.+-]+@[\w.-]+\.[A-Za-z]{2,}',public_text):
  raise RuntimeError(f'Identifying metadata remains in the {engine} public report')
 (published/f'{engine}.json').write_text(public_text)

file_data={}
for engine in engines:
 blocks=([json.loads(Path(f'{args.file_runs}-{direction}-{engine}/file-edits.json').read_text()) for direction in ['forward','reverse']]
         if args.file_runs else json.loads((evidence/f'file-edits-{engine}.json').read_text())['blocks'])
 file_data[engine]=file_medians(blocks)
 (evidence/f'file-edits-{engine}.json').write_text(json.dumps({'blocks':blocks,'mediansMs':file_data[engine]},indent=2))

def lead_over_second(values):
 ranked=sorted(value for value in values if value is not None)
 if len(ranked)<2:return '—'
 if ranked[0]<=0:raise ValueError('Speed comparisons require positive timings')
 return f'+{(ranked[1]/ranked[0]-1)*100:,.1f}%'

def table(rows,paired=True,native_reads=False,measurements=None):
 source=data if measurements is None else measurements
 headers=['Operation']+([f'{e} {v}' for e in ['SoloDB','LiteDB','MongoDB'] for v in ['Ordinary','Optimized']] if paired else ['SoloDB','LiteDB','MongoDB'])
 if native_reads:
  headers=['Read operation','SoloDB ReadAt','SoloDB stream/span','LiteDB stream/array','LiteDB stream/span','MongoDB stream/array','MongoDB stream/span']
 headers.append('Lead over second')
 lines=['| '+' | '.join(headers)+' |','|'+'---|'*len(headers)]
 same_api=False
 for key,label in rows:
  values=[];markers=[]
  for engine in engines:
   if paired:
    ordinary=source[engine][key+'.ordinary'];alternative=source[engine][key+'.optimized']
    values.extend([ordinary,alternative if native_reads else best_variant(ordinary,alternative)[0]])
    uses_ordinary=not native_reads and best_variant(ordinary,alternative)[1]=='ordinary'
    markers.extend(['','†' if uses_ordinary else ''])
    same_api=same_api or uses_ordinary
   else:
    values.append(source[engine][key]);markers.append('')
  low=min(values);cells=[(f'**{v:,.2f}**' if v==low else f'{v:,.2f}')+marker for v,marker in zip(values,markers)]
  contenders=[min(values[i:i+2]) for i in range(0,len(values),2)] if paired else values
  cells.append(lead_over_second(contenders))
  lines.append('| '+label+' | '+' | '.join(cells)+' |')
 note='\n\nMilliseconds; lower is faster.'
 if same_api:note+=' † Same API as ordinary.'
 return '\n'.join(lines)+note
sections={
 'counts':[('Count0','Count all documents'),('Count1','Count one prefix'),('Count2','Count two prefixes'),('Count3','Count unindexed tag')],
 'concurrent':[('Concurrent4x50','Four workers × 50 exact prefix counts')],
 'pages':[('Page0','First page'),('Page5000','Page at offset 5,000'),('Sequential10Pages','Ten sequential pages'),('Random10Pages','Ten pseudorandom pages')],
 'pointgroup':[('Point1000','1,000 individual point lookups'),('GroupBy','Group by username initial')],
 'files':[('RandomRead200x1KB','200 offset reads × 1 KiB')],
 'tags':[('Count3','Unindexed tag count'),('IndexedTagCount','Indexed tag count')]
}
article=args.output or root.parents[1]/'UnconcurrentBlog/Articles/ArticleSoloDBvsLiteDBAndMongoDB.md'
s=article.read_text()

def replace_table(heading, first_row, rendered, table_index=0, note=None):
 global s
 heading_match=re.search(rf'(?m)^{re.escape(heading)}$',s)
 if heading_match is None:raise RuntimeError(f'Missing article heading: {heading}')
 next_heading=re.search(r'(?m)^## ',s[heading_match.end():])
 section_end=heading_match.end()+next_heading.start() if next_heading else len(s)
 section=s[heading_match.end():section_end]
 matches=list(re.finditer(r'(?m)^\|[^\n]*(?:\n\|[^\n]*)+',section))
 if len(matches)<=table_index:raise RuntimeError(f'Missing table under {heading}')
 match=matches[table_index]
 if f'| {first_row} |' not in match.group():raise RuntimeError(f'Unexpected table under {heading}')
 start=heading_match.end()+match.start();end=heading_match.end()+match.end()
 if note:
  existing=re.match(r'\n\n'+re.escape(note)+r'[^\n]*',s[end:])
  if existing is None:raise RuntimeError(f'Missing table note under {heading}')
  end+=existing.end()
 s=s[:start]+rendered+s[end:]

replace_table('## Counts: let the database count','Count all documents',table(sections['counts']),note='Milliseconds; lower is faster.')
replace_table('### Four callers at once','Four workers × 50 exact prefix counts',table(sections['concurrent']),note='Milliseconds; lower is faster.')
replace_table('## Pages that change between calls','First page',table(sections['pages']),note='Milliseconds; lower is faster.')
replace_table('## Point reads and grouping','1,000 individual point lookups',table(sections['pointgroup']),note='Milliseconds; lower is faster.')
replace_table('## Atomic insertions','Insert 200,000 documents atomically',table([('Insert200000','Insert 200,000 documents atomically')],False),note='Milliseconds; lower is faster.')
replace_table('## Updates with a compound predicate','Native complex-predicate update',table([('ComplexNativeUpdate','Native complex-predicate update')],False),note='Milliseconds; lower is faster.')
replace_table('### Actually editing the files','Edit 100 KiB within a 6.25 MiB file',table([('FileEditRange','Edit 100 KiB within a 6.25 MiB file'),('FileExtendGap','Write 100 KiB at offset 100 MiB'),('FileGrow','Grow 6.25 MiB to 12.5 MiB'),('FileTruncate','Truncate 6.25 MiB to 3.125 MiB')],False,measurements=file_data),note='Milliseconds; lower is faster.')
replace_table('## Index construction and engine settings','Build common indexes and prepare statistics',table([('Index','Build common indexes and prepare statistics')],False),note='Milliseconds; lower is faster.')
preparation_work={'solo':'Compile four counts, a page, a point lookup and grouping','lite':'Construct native query builders and Bson projections','mongo':'Construct client filters, options, sort and pipeline definitions'}
preparation=['| Database | Client setup work | Once per retained set, ms |','|---|---|---:|']
for engine,display in zip(engines,['SoloDB','LiteDB','MongoDB']):
 preparation.append(f"| {display} | {preparation_work[engine]} | {data[engine]['Prepare']:,.2f} |")
replace_table('## Client setup and query preparation','SoloDB','\n'.join(preparation))
allrows=sections['counts']+sections['pages']+sections['pointgroup']+sections['concurrent']+[('IndexedTagCount','Indexed tag count')]
replace_table('## Complete query results','Count all documents',table(allrows),note='Milliseconds; lower is faster.')
# Extra experiments are independent of the main six-sample table.
tuning=[json.loads((evidence/f'tuning-{e}.json').read_text()) for e in engines]
tuning_data={}
for item in tuning:
 m={x['name']:x['medianMs'] for x in item['measurements']}
 tuning_data[item['engine']]={'before':m['SingleIndexesCount2.optimized'],'after':m['CompoundIndexCount2.optimized'],
                            'build':item['indexBuildMs'],'storage':item['bytesAfter']-item['bytesBefore']}
replace_table('## Can one index help a filter on two fields?','With separate indexes on each field',table([('before','With separate indexes on each field'),('after','With the additional index')],False,measurements=tuning_data),note='Milliseconds; lower is faster.')
builds=[tuning_data[e]['build'] for e in engines]
build_cells=[f'**{value:,.2f}**' if value==min(builds) else f'{value:,.2f}' for value in builds]
costs=['| One-time cost | SoloDB | LiteDB | MongoDB | Lead over second |','|---|---|---|---|---|',
       '| Build time, ms | '+' | '.join(build_cells)+' | '+lead_over_second(builds)+' |',
       '| Reported extra storage | '+' | '.join(f"{tuning_data[e]['storage']/1048576:,.2f} MiB" for e in engines)+' | — |']
replace_table('### What does the extra index cost?','Build time, ms','\n'.join(costs))
replace_table('## Files: more than upload and download','200 offset reads × 1 KiB',table(sections['files'],native_reads=True),note='Milliseconds; lower is faster.')
replace_table('## Tags with and without an index','Unindexed tag count',table(sections['tags']),note='Milliseconds; lower is faster.')
parser_report=json.loads((evidence/'parsers.json').read_text())
if parser_report.get('operation')!='deserialize-and-serialize':raise RuntimeError('Expected JSON round-trip measurements')
parsed=parser_report['results']
lines=['| JSON document, 10,000 round trips | UTF-8 bytes | SoloDB | LiteDB | MongoDB | Lead over second |','|---|---:|---|---|---|---|']
for document in parser_report['documents']:
 name=document['name']
 rows=[next(r for r in parsed if r['corpus']==name and r['parser']==e) for e in ['SoloDB','LiteDB','MongoDB']]
 values=[r.get('medianMs') for r in rows];low=min(v for v in values if v is not None)
 label=name.replace('-',' ').capitalize()
 lines.append('| '+label+f" | {document['utf8Bytes']:,} | "+' | '.join('Rejected' if v is None else f'**{v:,.2f}**' if v==low else f'{v:,.2f}' for v in values)+' | '+lead_over_second(values)+' |')
replace_table('## JSON round trips: deserialize, then serialize','Activity login','\n'.join(lines)+'\n\nMilliseconds, median of six rotated samples after warm-up.',note='Milliseconds, median of six rotated samples after warm-up.')
lines=['| JSON5-style input | SoloDB | LiteDB | MongoDB |','|---|---|---|---|']
for name in ['unquoted-key','trailing-comma','comment','hexadecimal']:
 accepted=[next(r for r in parsed if r['corpus']==name and r['parser']==e)['accepted'] for e in ['SoloDB','LiteDB','MongoDB']]
 cells=['**Accepted**' if yes and sum(accepted)==1 else 'Accepted' if yes else 'Rejected' for yes in accepted]
 lines.append('| '+name+' | '+' | '.join(cells)+' |')
replace_table('## JSON round trips: deserialize, then serialize','unquoted-key','\n'.join(lines),table_index=1)
article.write_text(s)
print('Updated measured tables in the article from retained samples')
