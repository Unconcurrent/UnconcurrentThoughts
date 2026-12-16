# Direct typed JSON observations

Two comparisons run from the same runner on the SoloDB 1.4.3 release package (SoloDB.1.4.3.nupkg), on .NET 10.0.16 linux-x64 under WSL2 with the net6.0 library target. DOTNET_TieredCompilation=0 was set only for each measuring process. Values are microseconds and current-thread managed bytes per operation, the median of five rotated samples after 64 warm-ups. Runtime, platform and warm-up scope do not establish NativeAOT throughput or cold-start performance.

**SoloDB direct against its own JsonValue tree** (ordinary.log, generated.log, reduced to comparison.json and comparison.md). The logs retain the actual admissions, omissions and five rotated 1,000-operation samples. The reducer compares only admitted equal wire output. Full output includes direct-only cases with no equal tree denominator; a direct-only case retains its measurement and records why the tree route could not produce the same output.

**SoloDB direct against System.Text.Json and Newtonsoft.Json** (engines-ordinary.log, engines-generated.log, reduced to engines.json and engines.md). Every engine reads the same input and every written result is checked by reading it back to the same value. System.Text.Json uses its source-generated context in both routes: stj-owned is JsonSerializer with default options, stj-writer drives the generated handler through a Utf8JsonWriter with an all-ranges encoder, stj reads with JsonSerializer.Deserialize. newtonsoft writes to a StringWriter and reads from a StringReader with one reused serializer; newtonsoft-stream goes through a UTF-8 stream. The engines differ only in escaping policy, recorded per case in the WIRE lines; exact-solo=False marks such a case. Cases without competitors (unicode-string and numeric roots) are SoloDB-only reads.

Model discovery (ordinary) and generated registration (generated) are separate SoloDB routes and their timings are not pooled. Generated registration occurs outside timing; its observed setup is retained in the generated logs.

This folder is the complete runner. Build TypedJson.csproj in Release against the package, check that the built SoloDB.dll equals lib/net6.0/SoloDB.dll inside it, then run:

```sh
dotnet build TypedJson.csproj -c Release --artifacts-path /tmp/typed-json-build
runner=/tmp/typed-json-build/bin/TypedJson/release/BenchMaster.dll
DOTNET_TieredCompilation=0 dotnet "$runner" ordinary > ordinary.log
DOTNET_TieredCompilation=0 dotnet "$runner" generated > generated.log
DOTNET_TieredCompilation=0 dotnet "$runner" ordinary engines > engines-ordinary.log
DOTNET_TieredCompilation=0 dotnet "$runner" generated engines > engines-generated.log
python3 summarize.py ordinary.log generated.log engines-ordinary.log engines-generated.log
```
