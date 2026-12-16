import json
from pathlib import Path
from report_reduction import best_variant, file_medians, main_medians, public_block, public_file_block

# One column per measured package. Every column comes from the same machine and session.
ENGINES = [
 ('solo143','solo','SoloDB 1.4.3','solodb-1.4.3'),
 ('solo130','solo','SoloDB 1.3.0','solodb-1.3.0'),
 ('lite','lite','LiteDB 5.0.21','litedb-5.0.21'),
 ('mongo','mongo','MongoDB 8.3.11','mongodb-8.3.11')]
QUERY_ROWS = [
 ('Count0','Count all documents'),('Count1','Count one prefix'),
 ('Count2','Count two prefixes'),('Count3','Count unindexed tag'),
 ('Page0','First page'),('Page5000','Page at offset 5,000'),
 ('Sequential10Pages','Ten sequential pages'),('Random10Pages','Ten pseudorandom pages'),
 ('Point1000','1,000 individual point lookups'),('GroupBy','Group by username initial'),
 ('Concurrent4x50','Four workers × 50 exact prefix counts'),('IndexedTagCount','Count indexed tag')]
WRITE_ROWS = [
 ('Insert200000','Insert 200,000 documents atomically'),('ComplexNativeUpdate','Complex-predicate native update'),
 ('Write200Files','Upload 200 files × 64 KiB'),('Read200x1KB','Read 200 prefixes × 1 KiB')]
READ_ROWS = [
 ('RandomRead200x1KB.ordinary','200 offset reads: SoloDB ReadAt; competitor array streams'),
 ('RandomRead200x1KB.optimized','200 offset reads: stream/span calls')]
PREPARATION_ROWS = [
 ('Index','Build common indexes and prepare statistics'),('Prepare','Prepare seven retained read shapes')]
FILE_ROWS = [('FileEditRange','Patch 100 KiB within 6.25 MiB'),
 ('FileExtendGap','Write 100 KiB at offset 100 MiB'),
 ('FileGrow','Grow to 12.5 MiB'),('FileTruncate','Truncate to 3.125 MiB')]


def render_release(root, prefix, file_prefix, environment, output):
 published=root/'published-reports'/'release-1.4'
 published.mkdir(parents=True,exist_ok=True)
 facts=json.loads(Path(environment).read_text())
 main={};files={}
 for run,engine,label,name in ENGINES:
  blocks=[json.loads(Path(f'{prefix}-{direction}-{run}/results.json').read_text()) for direction in ['forward','reverse']]
  if any(block['engine']!=engine or block['rows']!=200000 or block['iterations']!=3 for block in blocks):
   raise RuntimeError(f'Expected two {label} 200,000-row, three-sample blocks')
  medians=main_medians(blocks);main[run]=medians
  selected={key:{'medianMs':best_variant(medians[key+'.ordinary'],medians[key+'.optimized'])[0],
                 'variant':best_variant(medians[key+'.ordinary'],medians[key+'.optimized'])[1],
                 'ordinaryMs':medians[key+'.ordinary'],'alternativeMs':medians[key+'.optimized']}
            for key,_ in QUERY_ROWS}
  edits=[json.loads(Path(f'{file_prefix}-{direction}-{run}/file-edits.json').read_text()) for direction in ['forward','reverse']]
  if any(block['engine']!=engine or block['iterations']!=3 for block in edits):
   raise RuntimeError(f'Expected two {label} three-sample file-only blocks')
  files[run]=file_medians(edits)
  report={'package':label,'environment':facts,'blocks':[public_block(engine,block) for block in blocks],
          'mediansMs':medians,'selectedQueries':selected,
          'fileEdits':{'blocks':[public_file_block(block) for block in edits],'mediansMs':files[run]}}
  text=json.dumps(report,indent=2)+'\n'
  if any(marker in text for marker in ('/home/','/wrk/','/Users/','mongodb://','"lsid"','"$clusterTime"')):
   raise RuntimeError(f'Identifying metadata remains in the {label} public report')
  (published/f'{name}.json').write_text(text)
 lines=[]
 def table(title, rows, paired=False, source=None):
  data=source or main
  lines.extend(['### '+title,'','<div style="overflow-x: auto;">','',
                '| Operation | '+' | '.join(label for _,_,label,_ in ENGINES)+' |','|---|'+'---:|'*len(ENGINES)])
  for key,label in rows:
   cells=[]
   for run,_,_,_ in ENGINES:
    values=data[run]
    if paired:
     value,variant=best_variant(values[key+'.ordinary'],values[key+'.optimized'])
     cells.append((value,'†' if variant=='ordinary' else ''))
    else:cells.append((values[key],''))
   low=min(value for value,_ in cells)
   lines.append('| '+label+' | '+' | '.join((f'**{value:,.2f}**' if value==low else f'{value:,.2f}')+marker for value,marker in cells)+' |')
  lines.extend(['','</div>','','Milliseconds; lower is faster. The fastest column is bold.',''])
 table('Complete query results',QUERY_ROWS,True)
 lines.extend(['† The ordinary call supplied the result. Other cells use the retained or hinted alternative. Each API has six samples, three per block; the lower of the two medians is shown. The reports keep both APIs and both blocks.',''])
 table('Writes and file transfers',WRITE_ROWS)
 table('Offset file reads',READ_ROWS)
 lines.extend(['Both rows keep their named APIs, and each read returns the same checked 1 KiB.',''])
 table('Separate preparation observations',PREPARATION_ROWS)
 lines.extend(['Two observations each, one per block. Preparation is different client work: SoloDB translates retained queries, LiteDB constructs native builders and MongoDB constructs client definitions.',''])
 table('Separate file-edit workloads',FILE_ROWS,source=files)
 lines.extend(['Each sample starts from the same verified 6.25 MiB file. SoloDB writes at the offset and resizes in place; LiteDB and MongoDB read, modify and replace the whole file. The resulting bytes are equal; atomicity and sparse storage are not.',''])
 typed=json.loads((root/'published-reports'/'typed-json'/'comparison.json').read_text())
 model=[row for row in typed if row['case']=='output-model']
 if len(model)!=8 or any(row['indirect'] is None for row in model):
  raise RuntimeError('Expected both complete model routes and four owning operations')
 lines.extend(['### Direct typed JSON and the tree route','','<div style="overflow-x: auto;">','','| Route | Operation | Direct, µs | Through JsonValue, µs | Direct, managed B | Tree, managed B |','|---|---|---:|---:|---:|---:|'])
 for row in model:
  direct,tree=row['direct'],row['indirect']
  lines.append(f"| {row['route']} | {row['operation']} | {direct['median_us']:.3f} | {tree['median_us']:.3f} | {direct['bytes']:.0f} | {tree['bytes']:.0f} |")
 lines.extend(['','</div>','','A 225-character model, one case from the full report. Each cell is the median of five rotated 1,000-operation batches after 64 warm-ups. Bytes are managed allocations per call on the measuring thread.',''])
 output=output or root.parents[1]/'UnconcurrentBlog/Articles/ArticleSoloDB140Results.md'
 output.write_text('\n'.join(lines))
 print('Updated the SoloDB 1.4 release comparison; historical articles and reports are unchanged.')
