# Document database benchmark

The historical reports use SoloDB 1.3.0, LiteDB 5.0.21 and MongoDB.Driver 3.11.2 against MongoDB Community 8.3.11. Read METHODOLOGY.md for the workload and measurement contract. Their recorded diagnostics and timing samples remain unchanged.

## Build and run

Use .NET 9 or newer and put artifacts and databases under /tmp. Restore SoloDB from NuGet after publication. For a local release candidate with the same version as a previously restored package, use an isolated package cache and NuGet source mapping that resolves SoloDB only from the candidate directory. Adding another source alone can still select the cached package. Verify that the runner output SoloDB.dll matches the DLL inside the candidate package before measuring.

The project defaults to the historical SoloDB 1.3.0 package. Select another actual package with `-p:SoloDBVersion=VERSION` during restore and build. A locally prepared package is development evidence, even when its version matches a published package; it does not establish release availability.

```sh
dotnet build DocumentDatabases.csproj -c Release --artifacts-path /tmp/document-build
bash run-mongodb.sh /tmp/document-mongo
```

Keep the server command running in a separate terminal. It uses a single-node replica set, a 4 GiB WiredTiger cache and port 27028. In the benchmark terminal:

```sh
runner=/tmp/document-build/bin/DocumentDatabases/release/DocumentDatabases.dll
dotnet "$runner" mongo-init
dotnet "$runner" mongo-transaction-check /tmp/document-transactions

for engine in solo lite mongo; do
    dotnet "$runner" verify-retained "$engine" "/tmp/document-proof-$engine"
    dotnet "$runner" "$engine" "/tmp/document-forward-$engine" 200000 3
done
for engine in mongo lite solo; do
    dotnet "$runner" "$engine" "/tmp/document-reverse-$engine" 200000 3
done
```

Each output directory must be new. The runner deletes only its own closed insertion warm-up/sample databases; the final database and JSON report remain. MongoDB insertion fixtures are similarly dropped after they are closed and no longer used. Timed writes include one committed transaction per batch/update. Reads use snapshot concern. `BENCH_MONGO_URI` can override the local replica-set address.

Each report includes paired samples, managed client allocation, preparation, index build time, settings and plans. Every variant warms first and alternates execution order. Page sequences use the same deterministic offsets and return complete documents. Full document equality verifies the final update state. Compile is exercised on direct scalar counts, parameterized pages, point terminals and grouped projections.

Current SoloDB plans use public `GetSQL` and `ExplainQueryPlan` for fresh page queries at offsets 0 and 5000 and the grouped projection. They describe those LINQ sources at the diagnostic phase, rather than capture statements executed by retained delegates, count terminals or `GetById`; parameter bindings are not captured. Explanation clears prepared commands and stays outside timing at the original common/compound/tag schema phases. Existing later preparation and checked warm calls remain. Historical trace-derived reports describe their original runs.

`verify-retained solo` keeps its existing untimed 1,000-row value checks and then writes `diagnostics.json` with current engine settings and the public query diagnostics. It runs no timing samples. Inspect this artifact before starting a measured run.

## Additional experiments

Run these sequentially after the main measurements:

```sh
for engine in solo lite mongo; do
    dotnet "$runner" tuning "$engine" "/tmp/document-tuning-$engine" 200000
    dotnet "$runner" verify-existing "$engine" "/tmp/document-forward-$engine" 200000
    dotnet "$runner" verify-existing "$engine" "/tmp/document-reverse-$engine" 200000
done

dotnet "$runner" features /tmp/document-features

dotnet run --project Parsers/Parsers.csproj -c Release \
    --artifacts-path /tmp/document-parser-build -- /tmp/document-parser-results.json
```

Collect the remaining evidence after those experiments:

```sh
mkdir -p evidence
for engine in solo lite mongo; do
    cp "/tmp/document-tuning-$engine/tuning.json" "evidence/tuning-$engine.json"
    cp "/tmp/document-forward-$engine/verified-plans.json" "evidence/plans-$engine-forward.json"
    cp "/tmp/document-reverse-$engine/verified-plans.json" "evidence/plans-$engine-reverse.json"
done
cp /tmp/document-parser-results.json evidence/parsers.json
for engine in solo lite mongo; do
    dotnet "$runner" file-edits "$engine" "/tmp/document-files-forward-$engine" 3
done
for engine in mongo lite solo; do
    dotnet "$runner" file-edits "$engine" "/tmp/document-files-reverse-$engine" 3
done
python3 render-results.py --runs /tmp/document --file-runs /tmp/document-files
```

The generator reads both main run blocks, the separate file-edit blocks and the tuning/parser evidence, regenerates the combined local evidence files and updates the measured tables in UnconcurrentBlog/Articles/ArticleSoloDBvsLiteDBAndMongoDB.md. The article itself owns its prose and structure. Raw reports remain local. The site publishes the article, the runner, project and methodology, and three public reports with timing samples and plans but without run-specific connection metadata.

`tuning` compares the existing two-prefix query before and after adding each engine's native compound/expression index. It records build time, storage metric, plans and checked count results. MongoDB's extra-index alternative explicitly hints its compound index. The main tables use only the common single-field indexes.
SoloDB calls its public `Optimize()` method after adding the common, compound and tag indexes; the index-build timings include that call.

`verify-existing` is for a completed three-sample main run: it opens insert-3, checks every document against the deterministic final update state, captures indexed-tag plans, temporarily removes the tag index to capture the common schema, then restores it. It performs no timed benchmark. It is also the closure check used on the first block after the update oracle was strengthened.

`features` reproduces native SoloDB offset writes, zero-filled gaps and resizing, stream capabilities, and the separate LiteDB covered-grouping failure. It intentionally tests the failing LiteDB expression only in its own disposable database. Main measurements use the working grouped expression.

The JSON appendix compares deserialization into a document tree followed by serialization back to a string on ten fictional application records: two variants each of orders, customers, products, invoices and activity events. The checked-in Parsers/Documents JSON files are copied beside the executable and read before timing. Each parser receives the same text, with semantic verification, 1000 warm-up round trips and six rotating samples of 10000 round trips. Output values are checked after every sample, outside timing. Serializer configuration is constructed before timing. Reports preserve exact inputs, input and output UTF-8 sizes, allocations and combined timings. JSON5-style inputs are a separate acceptance matrix. It is not BSON binary decoding or typed-object deserialization.

## API alternatives

| Read | SoloDB | LiteDB | MongoDB |
|---|---|---|---|
| Exact count | Direct LongCount vs compiled same terminal | Typed count vs retained native count/covered projection | CountDocuments vs retained filter and existing-index hints |
| Page | LINQ vs parameterized Compile | New native builder vs retained builder with changing Offset | Native find vs retained definitions and timestamp hint |
| Point | GetById vs compiled Single | FindById vs FindOne with ID expression | Equality find vs primary-key hint |
| Group | LINQ grouping vs compiled grouping | New working grouping builder vs retained builder | Pipeline vs Username-index hint |

Each LiteDB concurrent worker owns its mutable builder. Covered field counts rely on this fixture's populated, non-null matching values. No estimated or cached counts are used.

File tests time and verify both native and emulated results. Range edits, a zero-filled gap, growth and truncation start from a verified 6.25 MiB file for every warm-up and measured sample. Reset and full-content validation are outside timing; required emulation reads, allocation and replacement uploads are inside. The resulting content is equivalent, while atomicity and storage behavior remain different. MongoDB offset reads enable GridFSDownloadOptions.Seekable. SoloDB uses ReadAt or OpenAt with a span; LiteDB uses its seekable read stream. Offset edits/resizing in LiteDB and MongoDB are full-buffer replacement emulations, not atomic random writes or sparse allocation. The edit table names the native and replacement paths and reports the cost of producing the same checked content.

## Reproduction findings

- MongoDB requires replica-set initialization for these transactions. A full 200,000-document atomic insert failed at a 2 GiB WiredTiger cache with code 388; successful measurements use 4 GiB. The failure is retained separately and supplies no benchmark timing.
- LiteDB 5.0.21 accepted the ordinary grouped COUNT expression. Its covered grouped COUNT over Username raised `page type must be index page`; the feature reproduction also recorded a checkpoint ObjectDisposedException afterwards.
- GridFS default download streams reject Position changes. The native Seekable option passes the offset byte checks.
- SoloDB scalar counts use direct compiled terminal calls; materialized results use the same Compile API.

Stop the disposable server with SIGTERM and wait for it to exit before removing its directory. Remove only the directories created by this reproduction after preserving reports. Nothing is run against a production service.

Preparation times measure seven client read shapes. SoloDB compiles query delegates, LiteDB constructs builders, and MongoDB constructs client definitions; no server planning is included in MongoDB preparation. These are startup costs for different work, not a compiler ranking.

The report records `sameApiOperations`. For those rows the runner validates the retained call but measures only the ordinary call; the generator displays that one median in both columns. All genuinely different query formulations, hints and compiled SoloDB calls retain paired measurements. The article compares Ordinary with Optimized: the fastest verified implementation for each operation, selected by the lower complete-population median. A dagger means the optimized cell uses the same API as ordinary. Raw reports preserve both candidates; named file-read columns retain their own call timings. `finalUpdateBody` records the final fixture state used by `verify-existing`.


## File-edit measurements

The four edit workloads start with a 6.25 MiB file: a 100 KiB patch at 400 KiB, a 100 KiB patch at 100 MiB, growth to 12.5 MiB, and truncation to 3.125 MiB. File-only runs use fresh file databases and do not repeat document insertion or query measurements. The commands above run the two engine orders sequentially against the existing MongoDB server.

The generator reads these separate six-sample populations for the edit table. Earlier edit sizes in historical main-run reports are not used for that table. Complete initial and resulting bytes are checked outside timing for every warm-up and sample. Query results and random-read measurements remain separate.
