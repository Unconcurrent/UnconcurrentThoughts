### Complete query results

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Count all documents | 0.16 | 0.20 | 69.44† | 22.40 |
| Count one prefix | 2.80 | 2.97 | 18.05 | 5.32† |
| Count two prefixes | 40.96 | 38.56 | 310.64† | 84.22† |
| Count unindexed tag | 100.48 | 101.11 | 312.56 | 69.19† |
| First page | 3.05 | 5.64 | 129.43† | 1.72 |
| Page at offset 5,000 | 12.14 | 14.12 | 134.13† | 24.57 |
| Ten sequential pages | 55.13 | 65.66† | 1,307.29† | 31.38 |
| Ten pseudorandom pages | 221.41 | 199.89 | 1,310.24† | 1,060.72 |
| 1,000 individual point lookups | 8.39† | 10.30† | 27.42† | 96.44† |
| Group by username initial | 68.07 | 61.94 | 979.02† | 54.34 |
| Four workers × 50 exact prefix counts | 153.25 | 142.55 | 1,194.75 | 258.67† |
| Count indexed tag | 2.79 | 2.63 | 16.35 | 4.98† |

</div>

Milliseconds; lower is faster.

† The ordinary call supplied the selected result. Other cells select the retained or hinted alternative. Each candidate is the median of all six samples for that API; the lower of those two medians supplies the displayed cell. The raw reports preserve both APIs and both blocks.

### Writes and file transfers

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Insert 200,000 documents atomically | 2,847.26 | 2,269.75 | 1,597.62 | 1,629.71 |
| Complex-predicate native update | 63.22 | 56.98 | 122.53 | 207.17 |
| Upload 200 files × 64 KiB | 73.41 | 76.57 | 97.60 | 801.59 |
| Read 200 prefixes × 1 KiB | 4.88 | 6.80 | 17.17 | 52.64 |

</div>

Milliseconds; lower is faster.

### Offset file reads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| 200 offset reads: SoloDB ReadAt; competitor array streams | 5.12 | 7.03 | 14.72 | 50.93 |
| 200 offset reads: stream/span calls | 5.07 | 7.12 | 14.94 | 50.57 |

</div>

Milliseconds; lower is faster.

The two offset-read rows retain their named APIs; they do not select the faster variant. Each read returns the same checked 1 KiB.

### Separate preparation observations

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Build common indexes and prepare statistics | 880.48 | 722.79 | 9,016.43 | 735.02 |
| Prepare seven retained read shapes | 191.30 | 137.20 | 22.07 | 8.68 |

</div>

Milliseconds; lower is faster.

These medians have two observations, one per block. Preparation performs different client work: SoloDB translates retained queries, LiteDB constructs native builders, and MongoDB constructs client definitions. They are not equivalent compiler workloads.

### Separate file-edit workloads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Patch 100 KiB within 6.25 MiB | 0.66 | 1.06 | 31.82 | 25.36 |
| Write 100 KiB at offset 100 MiB | 0.55 | 1.08 | 158.70 | 175.89 |
| Grow to 12.5 MiB | 0.18 | 0.58 | 25.59 | 30.79 |
| Truncate to 3.125 MiB | 0.46 | 0.75 | 13.59 | 16.11 |

</div>

Milliseconds; lower is faster.

Each sample starts from the same verified 6.25 MiB input. SoloDB uses native offset writes and resizing; LiteDB and MongoDB read, modify and replace the complete file. Equal resulting bytes do not imply equal atomicity or sparse-storage behavior. These are separate file-only populations.

### Direct typed JSON and the tree route

<div style="overflow-x: auto;">

| Route | Operation | Direct, µs | Through JsonValue, µs | Direct, managed B | Tree, managed B |
|---|---|---:|---:|---:|---:|
| ordinary | write-utf16 | 0.584 | 2.767 | 1288 | 3240 |
| ordinary | write-utf8 | 0.474 | 3.030 | 688 | 2640 |
| ordinary | read-utf16 | 1.343 | 3.973 | 304 | 2920 |
| ordinary | read-utf8 | 1.379 | 3.420 | 304 | 2920 |
| generated | write-utf16 | 0.609 | 2.656 | 1288 | 3240 |
| generated | write-utf8 | 0.479 | 2.811 | 688 | 2640 |
| generated | read-utf16 | 1.332 | 3.993 | 304 | 2920 |
| generated | read-utf8 | 1.373 | 3.491 | 304 | 2920 |

</div>

This 225-character model is one case from the full report. Each cell is the median of five rotated 1,000-operation batches after 64 warm-ups. These bytes are current-thread managed allocations per call; database reports use total managed allocation and are a separate measurement.
