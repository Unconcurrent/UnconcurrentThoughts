### Complete query results

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Count all documents | 0.17 | 0.20 | 69.44† | 22.40 |
| Count one prefix | 2.88 | 2.97 | 18.05 | 5.32† |
| Count two prefixes | 40.47 | 38.56 | 310.64† | 84.22† |
| Count unindexed tag | 101.60 | 101.11 | 312.56 | 69.19† |
| First page | 2.96 | 5.64 | 129.43† | 1.72 |
| Page at offset 5,000 | 12.41 | 14.12 | 134.13† | 24.57 |
| Ten sequential pages | 56.90 | 65.66† | 1,307.29† | 31.38 |
| Ten pseudorandom pages | 220.62 | 199.89 | 1,310.24† | 1,060.72 |
| 1,000 individual point lookups | 8.32† | 10.30† | 27.42† | 96.44† |
| Group by username initial | 66.87 | 61.94 | 979.02† | 54.34 |
| Four workers × 50 exact prefix counts | 152.98 | 142.55 | 1,194.75 | 258.67† |
| Count indexed tag | 2.78 | 2.63 | 16.35 | 4.98† |

</div>

Milliseconds; lower is faster.

† The ordinary call supplied the selected result. Other cells select the retained or hinted alternative. Each candidate is the median of all six samples for that API; the lower of those two medians supplies the displayed cell. The raw reports preserve both APIs and both blocks.

### Writes and file transfers

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Insert 200,000 documents atomically | 2,851.87 | 2,269.75 | 1,597.62 | 1,629.71 |
| Complex-predicate native update | 61.82 | 56.98 | 122.53 | 207.17 |
| Upload 200 files × 64 KiB | 72.18 | 76.57 | 97.60 | 801.59 |
| Read 200 prefixes × 1 KiB | 4.76 | 6.80 | 17.17 | 52.64 |

</div>

Milliseconds; lower is faster.

### Offset file reads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| 200 offset reads: SoloDB ReadAt; competitor array streams | 5.12 | 7.03 | 14.72 | 50.93 |
| 200 offset reads: stream/span calls | 4.95 | 7.12 | 14.94 | 50.57 |

</div>

Milliseconds; lower is faster.

The two offset-read rows retain their named APIs; they do not select the faster variant. Each read returns the same checked 1 KiB.

### Separate preparation observations

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Build common indexes and prepare statistics | 884.98 | 722.79 | 9,016.43 | 735.02 |
| Prepare seven retained read shapes | 193.81 | 137.20 | 22.07 | 8.68 |

</div>

Milliseconds; lower is faster.

These medians have two observations, one per block. Preparation performs different client work: SoloDB translates retained queries, LiteDB constructs native builders, and MongoDB constructs client definitions. They are not equivalent compiler workloads.

### Separate file-edit workloads

<div style="overflow-x: auto;">

| Operation | SoloDB 1.4 candidate | SoloDB 1.3 historical | LiteDB historical | MongoDB historical |
|---|---:|---:|---:|---:|
| Patch 100 KiB within 6.25 MiB | 0.71 | 1.06 | 31.82 | 25.36 |
| Write 100 KiB at offset 100 MiB | 0.55 | 1.08 | 158.70 | 175.89 |
| Grow to 12.5 MiB | 0.19 | 0.58 | 25.59 | 30.79 |
| Truncate to 3.125 MiB | 0.51 | 0.75 | 13.59 | 16.11 |

</div>

Milliseconds; lower is faster.

Each sample starts from the same verified 6.25 MiB input. SoloDB uses native offset writes and resizing; LiteDB and MongoDB read, modify and replace the complete file. Equal resulting bytes do not imply equal atomicity or sparse-storage behavior. These are separate file-only populations.

### Direct typed JSON and the tree route

<div style="overflow-x: auto;">

| Route | Operation | Direct, µs | Through JsonValue, µs | Direct, managed B | Tree, managed B |
|---|---|---:|---:|---:|---:|
| ordinary | write-utf16 | 0.604 | 2.719 | 1288 | 3240 |
| ordinary | write-utf8 | 0.465 | 2.871 | 688 | 2640 |
| ordinary | read-utf16 | 1.337 | 3.858 | 304 | 2920 |
| ordinary | read-utf8 | 1.362 | 3.514 | 304 | 2920 |
| generated | write-utf16 | 0.609 | 2.804 | 1288 | 3240 |
| generated | write-utf8 | 0.491 | 2.841 | 688 | 2640 |
| generated | read-utf16 | 1.326 | 3.882 | 304 | 2920 |
| generated | read-utf8 | 1.349 | 3.409 | 304 | 2920 |

</div>

This 225-character model is one case from the full report. Each cell is the median of five rotated 1,000-operation batches after 64 warm-ups. These bytes are current-thread managed allocations per call; database reports use total managed allocation and are a separate measurement.
