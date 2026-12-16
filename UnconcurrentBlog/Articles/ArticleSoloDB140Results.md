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

Each cell is the faster of the ordinary and the compiled call, as a median of six samples; † marks the ordinary call.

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

Each sample starts from the same 6.25 MiB file. SoloDB writes at the offset and resizes in place; LiteDB and MongoDB read, change and replace the whole file.

### JSON against System.Text.Json and Newtonsoft

<div style="overflow-x: auto;">

| Case | Operation | SoloDB 1.4.3 | System.Text.Json | Newtonsoft 13.0.4 |
|---|---|---:|---:|---:|
| Model, 237 B | Write | **0.415** (696) | 1.187 (264) | 3.084 (2,792) |
| Model, 237 B | Read | **1.664** (416) | 2.370 (960) | 5.089 (3,728) |
| Nested, escaped Unicode | Write | **0.636** (1,296) | 1.614 (344) | 3.557 (3,592) |
| Nested, escaped Unicode | Read | **2.552** (1,640) | 3.035 (1,016) | 5.932 (6,072) |
| String of 1,202 characters | Write | 1.859 (3,456) | **0.409** (1,232) | 1.821 (9,128) |
| String of 1,202 characters | Read | 0.617 (2,424) | **0.335** (2,424) | 3.191 (11,336) |
| int[9] | Write | **0.111** (200) | 0.325 (48) | 0.860 (1,064) |
| int[9] | Read | **0.424** (208) | 0.517 (280) | 1.277 (2,784) |
| int[4096], 21 KB | Write | **41.4** (87,072) | 87.1 (21,448) | 254.2 (212,384) |
| int[4096], 21 KB | Read | **149.3** (32,976) | 191.1 (49,456) | 321.2 (192,840) |

</div>

Microseconds; lower is faster; the fastest is bold. System.Text.Json uses its source generator. Median of five batches after warm-up; SoloDB's build-time generated route is within 5% of these and allocates the same. The full report has UTF-16 as well.
