# Direct typed JSON observations

The ordinary and generated logs retain the actual admissions, omissions and five rotated 1,000-operation samples after 64 warm-ups. The reducer validates complete samples and compares only admitted equal wire output. Run it with the ordinary and generated log paths to reproduce comparison.json and comparison.md. Values are microseconds and current-thread managed bytes per operation.

These are SoloDB direct typed versus explicit JsonValue tree operations in the published SoloDB 1.4.2 package, running on .NET 10.0.16 linux-x64 under WSL2 with the net6.0 library target. DOTNET_TieredCompilation=0 was set only for each of these two processes. The Newtonsoft and System.Text.Json environment metadata does not establish competitor measurements in this output scope. Generated registration occurs outside timing; its observed setup is retained in the generated log. Runtime, platform and warm-up scope do not establish NativeAOT throughput or cold-start performance.

This folder is the complete runner. Build TypedJson.csproj in Release, then run the BenchMaster output once with `ordinary` and once with `generated`, each with DOTNET_TieredCompilation=0:

```sh
dotnet build TypedJson.csproj -c Release --artifacts-path /tmp/typed-json-build
runner=/tmp/typed-json-build/bin/TypedJson/release/BenchMaster.dll
DOTNET_TieredCompilation=0 dotnet "$runner" ordinary > ordinary.log
DOTNET_TieredCompilation=0 dotnet "$runner" generated > generated.log
python3 summarize.py ordinary.log generated.log
```

Model discovery and generated registration are separate routes and their timings are not pooled. Full output includes direct-only cases with no equal tree denominator. The tree route cannot represent the widest floating-point, Half and BigInteger outputs in its Decimal numbers, and in 1.4.2 JsonValue.Serialize of a Char raises InvalidCastException; those cases keep their direct measurements and record the reason as an omission.
