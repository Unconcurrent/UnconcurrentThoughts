### Complete query results

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.2 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Count all documents | **0.16** | 0.22 | 99.28† | 28.12 |
| Count one prefix | **3.46** | 3.71 | 21.13 | 6.50 |
| Count two prefixes | 48.48 | **48.13** | 425.41 | 95.26† |
| Count unindexed tag | 141.03† | 140.32 | 408.56 | **81.97**† |
| First page | 78.59 | 6.86 | 162.83† | **2.26** |
| Page at offset 5,000 | 89.90 | **17.88** | 163.51† | 29.10 |
| Ten sequential pages | 826.05 | 95.27 | 1,609.37† | **39.64** |
| Ten pseudorandom pages | 1,046.72† | **251.62** | 1,642.73† | 1,260.27† |
| 1,000 individual point lookups | **9.82**† | 15.11† | 31.24† | 263.08† |
| Group by username initial | 83.32 | 81.30 | 1,262.51† | **70.93** |
| Four workers × 50 exact prefix counts | 160.65 | **160.08** | 1,337.40 | 299.39 |
| Count indexed tag | **2.22** | 3.44 | 20.73 | 6.84† |

</div>

Milliseconds; lower is faster. The fastest column is bold.

† The ordinary call supplied the result. Other cells use the retained or hinted alternative. Each API has six samples, three per block; the lower of the two medians is shown. The reports keep both APIs and both blocks.

### Writes and file transfers

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.2 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Insert 200,000 documents atomically | 3,333.56 | 3,268.61 | 2,668.80 | **2,267.98** |
| Complex-predicate native update | 81.57 | **79.59** | 156.98 | 237.94 |
| Upload 200 files × 64 KiB | **29.75** | 142.91 | 152.57 | 520.56 |
| Read 200 prefixes × 1 KiB | **5.34** | 10.70 | 19.79 | 120.75 |

</div>

Milliseconds; lower is faster. The fastest column is bold.

### Offset file reads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.2 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| 200 offset reads: SoloDB ReadAt; competitor array streams | **5.58** | 10.58 | 19.94 | 119.84 |
| 200 offset reads: stream/span calls | **5.51** | 10.46 | 18.30 | 116.35 |

</div>

Milliseconds; lower is faster. The fastest column is bold.

Both rows keep their named APIs, and each read returns the same checked 1 KiB.

### Separate preparation observations

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.2 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Build common indexes and prepare statistics | 1,225.55 | 1,042.84 | 12,573.79 | **974.53** |
| Prepare seven retained read shapes | 223.34 | 143.17 | 24.66 | **7.62** |

</div>

Milliseconds; lower is faster. The fastest column is bold.

Two observations each, one per block. Preparation is different client work: SoloDB translates retained queries, LiteDB constructs native builders and MongoDB constructs client definitions.

### Separate file-edit workloads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.2 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Patch 100 KiB within 6.25 MiB | **0.41** | 1.34 | 50.28 | 39.49 |
| Write 100 KiB at offset 100 MiB | **0.45** | 1.07 | 334.93 | 293.96 |
| Grow to 12.5 MiB | **0.16** | 0.60 | 49.64 | 50.76 |
| Truncate to 3.125 MiB | **0.55** | 0.86 | 27.56 | 22.88 |

</div>

Milliseconds; lower is faster. The fastest column is bold.

Each sample starts from the same verified 6.25 MiB file. SoloDB writes at the offset and resizes in place; LiteDB and MongoDB read, modify and replace the whole file. The resulting bytes are equal; atomicity and sparse storage are not.

### Direct typed JSON and the tree route

<div style="overflow-x: auto;">

| Route | Operation | Direct, µs | Through JsonValue, µs | Direct, managed B | Tree, managed B |
|---|---|---:|---:|---:|---:|
| ordinary | write-utf16 | 0.422 | 2.660 | 1288 | 3240 |
| ordinary | write-utf8 | 0.334 | 3.012 | 688 | 2640 |
| ordinary | read-utf16 | 1.356 | 5.297 | 304 | 3928 |
| ordinary | read-utf8 | 1.388 | 4.440 | 304 | 3928 |
| generated | write-utf16 | 0.395 | 2.662 | 1288 | 3240 |
| generated | write-utf8 | 0.333 | 2.984 | 688 | 2640 |
| generated | read-utf16 | 1.292 | 5.126 | 304 | 3928 |
| generated | read-utf8 | 1.356 | 4.478 | 304 | 3928 |

</div>

A 225-character model, one case from the full report. Each cell is the median of five rotated 1,000-operation batches after 64 warm-ups. Bytes are managed allocations per call on the measuring thread.
