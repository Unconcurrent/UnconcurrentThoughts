### Complete query results

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.3 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Count all documents | **0.16** | 0.23 | 97.08† | 27.76 |
| Count one prefix | **2.69** | 3.73 | 20.55 | 6.71 |
| Count two prefixes | **42.30** | 47.67 | 411.70 | 95.18 |
| Count unindexed tag | 137.56 | 140.22 | 406.05 | **80.67**† |
| First page | **2.11** | 6.87 | 162.86† | 2.29 |
| Page at offset 5,000 | **12.10** | 18.09 | 160.86† | 29.11 |
| Ten sequential pages | 46.50 | 72.82† | 1,614.21† | **38.35**† |
| Ten pseudorandom pages | **219.11** | 255.89 | 1,635.49† | 1,262.74† |
| 1,000 individual point lookups | **9.80**† | 14.93† | 39.28† | 258.41† |
| Group by username initial | 77.01 | 81.61 | 1,241.45† | **72.61** |
| Four workers × 50 exact prefix counts | **123.30** | 161.97 | 1,347.39 | 301.75 |
| Count indexed tag | **1.71** | 3.45 | 23.27 | 6.28† |

</div>

Milliseconds; lower is faster. The fastest column is bold.

† The ordinary call supplied the result. Other cells use the retained or hinted alternative. Each API has six samples, three per block; the lower of the two medians is shown. The reports keep both APIs and both blocks.

### Writes and file transfers

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.3 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Insert 200,000 documents atomically | 3,213.64 | 3,291.08 | 2,625.50 | **2,143.30** |
| Complex-predicate native update | **63.99** | 79.76 | 158.02 | 237.25 |
| Upload 200 files × 64 KiB | **29.52** | 138.60 | 154.82 | 510.82 |
| Read 200 prefixes × 1 KiB | **5.25** | 10.62 | 17.90 | 120.65 |

</div>

Milliseconds; lower is faster. The fastest column is bold.

### Offset file reads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.3 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| 200 offset reads: SoloDB ReadAt; competitor array streams | **5.92** | 10.17 | 17.96 | 115.56 |
| 200 offset reads: stream/span calls | **6.11** | 10.31 | 18.07 | 114.82 |

</div>

Milliseconds; lower is faster. The fastest column is bold.

Both rows keep their named APIs, and each read returns the same checked 1 KiB.

### Separate preparation observations

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.3 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Build common indexes and prepare statistics | 1,162.29 | 1,033.25 | 12,409.49 | **932.76** |
| Prepare seven retained read shapes | 217.49 | 143.95 | 24.64 | **7.62** |

</div>

Milliseconds; lower is faster. The fastest column is bold.

Two observations each, one per block. Preparation is different client work: SoloDB translates retained queries, LiteDB constructs native builders and MongoDB constructs client definitions.

### Separate file-edit workloads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4.3 | SoloDB 1.3.0 | LiteDB 5.0.21 | MongoDB 8.3.11 |
|---|---:|---:|---:|---:|
| Patch 100 KiB within 6.25 MiB | **0.44** | 1.49 | 50.44 | 39.99 |
| Write 100 KiB at offset 100 MiB | **0.45** | 1.08 | 259.85 | 318.81 |
| Grow to 12.5 MiB | **0.15** | 0.64 | 46.90 | 48.08 |
| Truncate to 3.125 MiB | **0.51** | 0.87 | 26.69 | 23.17 |

</div>

Milliseconds; lower is faster. The fastest column is bold.

Each sample starts from the same verified 6.25 MiB file. SoloDB writes at the offset and resizes in place; LiteDB and MongoDB read, modify and replace the whole file. The resulting bytes are equal; atomicity and sparse storage are not.

### Direct typed JSON and the tree route

<div style="overflow-x: auto;">

| Route | Operation | Direct, µs | Through JsonValue, µs | Direct, managed B | Tree, managed B |
|---|---|---:|---:|---:|---:|
| ordinary | write-utf16 | 0.401 | 2.551 | 1288 | 3240 |
| ordinary | write-utf8 | 0.338 | 2.864 | 688 | 2640 |
| ordinary | read-utf16 | 1.303 | 5.010 | 304 | 3928 |
| ordinary | read-utf8 | 1.357 | 4.421 | 304 | 3928 |
| generated | write-utf16 | 0.407 | 2.669 | 1288 | 3240 |
| generated | write-utf8 | 0.347 | 2.826 | 688 | 2640 |
| generated | read-utf16 | 1.339 | 5.160 | 304 | 3928 |
| generated | read-utf8 | 1.359 | 4.426 | 304 | 3928 |

</div>

A 225-character model, one case from the full report. Each cell is the median of five rotated 1,000-operation batches after 64 warm-ups. Bytes are managed allocations per call on the measuring thread.
