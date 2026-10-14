# Direct typed JSON observations

The ordinary and generated logs retain the actual admissions, omissions and five rotated 1,000-operation samples after 64 warm-ups. The reducer validates complete samples and compares only admitted equal wire output. Run it with the ordinary and generated log paths to reproduce comparison.json and comparison.md. Values are microseconds and current-thread managed bytes per operation.

These are SoloDB direct typed versus explicit JsonValue tree operations, running on .NET 10.0.12 x64 with the net6.0 library target. DOTNET_TieredCompilation=0 was set only for each of these two processes. The Newtonsoft and System.Text.Json environment metadata does not establish competitor measurements in this output scope. Generated registration occurs outside timing; its observed setup is retained in the generated log. Runtime, platform and warm-up scope do not establish NativeAOT throughput or cold-start performance.

The measured bodies are from the repository BenchMaster typed-json output scope. The copied output and comparison sources show the owning publication and read operations; use the complete repository project and its generated contracts to build the runner. Model discovery and generated registration are separate routes and their timings are not pooled. Full output includes slow cells and direct-only cases with no equal tree denominator.
