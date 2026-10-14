import json
from pathlib import Path
from report_reduction import best_variant, file_medians, main_medians, public_block, public_file_block

QUERY_ROWS = [
 ('Count0','Count all documents'),('Count1','Count one prefix'),
 ('Count2','Count two prefixes'),('Count3','Count unindexed tag'),
 ('Page0','First page'),('Page5000','Page at offset 5,000'),
 ('Sequential10Pages','Ten sequential pages'),('Random10Pages','Ten pseudorandom pages'),
 ('Point1000','1,000 individual point lookups'),('GroupBy','Group by username initial'),
 ('Concurrent4x50','Four workers × 50 exact prefix counts'),('IndexedTagCount','Count indexed tag')]
FILE_ROWS = [('FileEditRange','Patch 100 KiB within 6.25 MiB'),
 ('FileExtendGap','Write 100 KiB at offset 100 MiB'),
 ('FileGrow','Grow to 12.5 MiB'),('FileTruncate','Truncate to 3.125 MiB')]


def render_candidate(root, prefix, file_prefix, output):
 published=root/'published-reports'
 historical={engine:json.loads((published/(engine+'.json')).read_text()) for engine in ['solo','lite','mongo']}
 for report in historical.values():
  if main_medians(report['blocks'])!=report['mediansMs']:
   raise RuntimeError('Historical main medians do not reproduce from their samples')
 blocks=[json.loads(Path(f'{prefix}-{direction}-solo/results.json').read_text()) for direction in ['forward','reverse']]
 if any(block['engine']!='solo' or block['rows']!=200000 or block['iterations']!=3 for block in blocks):
  raise RuntimeError('Expected two SoloDB 200,000-row, three-sample blocks')
 medians=main_medians(blocks)
 selected={key:{'medianMs':best_variant(medians[key+'.ordinary'],medians[key+'.optimized'])[0],
                'variant':best_variant(medians[key+'.ordinary'],medians[key+'.optimized'])[1],
                'ordinaryMs':medians[key+'.ordinary'],'alternativeMs':medians[key+'.optimized']}
           for key,_ in QUERY_ROWS}
 report={'packageVersion':'1.4.0','blocks':[public_block('solo',block) for block in blocks],
         'mediansMs':medians,'selectedQueries':selected}
 published.mkdir(exist_ok=True)
 (published/'solo-1.4.json').write_text(json.dumps(report,indent=2)+'\n')
 datasets=[medians]+[historical[engine]['mediansMs'] for engine in ['solo','lite','mongo']]
 lines=[]
 def table(title, rows, paired=False, source=None):
  data=datasets if source is None else source
  lines.extend(['### '+title,'','<div style="overflow-x: auto;">','','| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |',
                '|---|---:|---:|---:|---:|'])
  for key,label in rows:
   cells=[]
   for values in data:
    if paired:
     value,variant=best_variant(values[key+'.ordinary'],values[key+'.optimized'])
     cells.append(f'{value:,.2f}'+('†' if variant=='ordinary' else ''))
    else:cells.append(f'{values[key]:,.2f}')
   lines.append('| '+label+' | '+' | '.join(cells)+' |')
  lines.extend(['','</div>','','Milliseconds; lower is faster.',''])
 table('Complete query results',QUERY_ROWS,True)
 lines.extend(['† The ordinary call supplied the selected result. Other cells select the retained or hinted alternative. Each candidate is the median of all six samples for that API; the lower of those two medians supplies the displayed cell. The raw reports preserve both APIs and both blocks.',''])
 table('Writes and file transfers',[
  ('Insert200000','Insert 200,000 documents atomically'),('ComplexNativeUpdate','Complex-predicate native update'),
  ('Write200Files','Upload 200 files × 64 KiB'),('Read200x1KB','Read 200 prefixes × 1 KiB')])
 table('Offset file reads',[
  ('RandomRead200x1KB.ordinary','200 offset reads: SoloDB ReadAt; competitor array streams'),
  ('RandomRead200x1KB.optimized','200 offset reads: stream/span calls')])
 lines.extend(['The two offset-read rows retain their named APIs; they do not select the faster variant. Each read returns the same checked 1 KiB.',''])
 table('Separate preparation observations',[
  ('Index','Build common indexes and prepare statistics'),('Prepare','Prepare seven retained read shapes')])
 lines.extend(['These medians have two observations, one per block. Preparation performs different client work: SoloDB translates retained queries, LiteDB constructs native builders, and MongoDB constructs client definitions. They are not equivalent compiler workloads.',''])
 if file_prefix:
  history=json.loads((published/'file-edits-history.json').read_text())
  for report in history.values():
   if file_medians(report['blocks'])!=report['mediansMs']:
    raise RuntimeError('Historical file medians do not reproduce from their samples')
  files=[json.loads(Path(f'{file_prefix}-{direction}-solo/file-edits.json').read_text()) for direction in ['forward','reverse']]
  if any(block['engine']!='solo' or block['iterations']!=3 for block in files):
   raise RuntimeError('Expected two SoloDB three-sample file-only blocks')
  file_values=file_medians(files)
  (published/'solo-1.4-file-edits.json').write_text(json.dumps({
    'packageVersion':'1.4.0','blocks':[public_file_block(block) for block in files],
    'mediansMs':file_values},indent=2)+'\n')
  table('Separate file-edit workloads',FILE_ROWS,source=[file_values]+[history[engine]['mediansMs'] for engine in ['solo','lite','mongo']])
  lines.extend(['Each sample starts from the same verified 6.25 MiB input. SoloDB uses native offset writes and resizing; LiteDB and MongoDB read, modify and replace the complete file. Equal resulting bytes do not imply equal atomicity or sparse-storage behavior. These are separate file-only populations.',''])
 typed=json.loads((published/'typed-json/comparison.json').read_text())
 model=[row for row in typed if row['case']=='output-model']
 if len(model)!=8 or any(row['indirect'] is None for row in model):
  raise RuntimeError('Expected both complete model routes and four owning operations')
 lines.extend(['### Direct typed JSON and the tree route','','<div style="overflow-x: auto;">','','| Route | Operation | Direct, µs | Through JsonValue, µs | Direct, managed B | Tree, managed B |','|---|---|---:|---:|---:|---:|'])
 for row in model:
  direct,tree=row['direct'],row['indirect']
  lines.append(f"| {row['route']} | {row['operation']} | {direct['median_us']:.3f} | {tree['median_us']:.3f} | {direct['bytes']:.0f} | {tree['bytes']:.0f} |")
 lines.extend(['','</div>','','This 225-character model is one case from the full report. Each cell is the median of five rotated 1,000-operation batches after 64 warm-ups. These bytes are current-thread managed allocations per call; database reports use total managed allocation and are a separate measurement.',''])
 output=output or root.parents[1]/'UnconcurrentBlog/Articles/ArticleSoloDB140Results.md'
 output.write_text('\n'.join(lines))
 print('Updated candidate comparison only; historical articles and reports are unchanged.')
