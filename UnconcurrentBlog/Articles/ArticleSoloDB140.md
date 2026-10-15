SoloDB 1.4 is being prepared. The published package is still 1.3.0; the examples below describe the upcoming version and should be used with that version once it is released. This article is a development preview; it does not announce a published package.

SoloDB is an embedded .NET document database backed by SQLite JSONB. The upcoming version adds generated type operations for NativeAOT, direct typed JSON conversion, exact Decimal and BigInteger storage and queries, filesystem events and references to files and directories. The same operation policies serve ordinary JIT applications, so NativeAOT support does not create a separate database implementation.

## Generate operations for your own models

The SoloDB package contains the C# generator, F# provider and build integration. Applications keep their original model types and visibility; private models need not become public, and models do not need partial declarations.

In C#, register the generated operations before their first use:

```csharp
using SoloDatabase;

internal sealed class Person
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
}

internal static class Program
{
    private static void Main()
    {
        SoloDBAOT.Register();
        using var db = new SoloDB("memory:people");
        var people = db.GetCollection<Person>();
        long id = people.Insert(new Person { Name = "Ada" });
        System.Console.WriteLine(people.GetById(id).Name);
    }
}
```

The typed collection use supplies an inferred root. An explicit model attribute can select a root when needed. Each project registers its own operations, including libraries used by an application. Successful repeated registration is a no-op. Keep package build assets and generated runtime helpers; compiler tooling is not copied into application output.

Ordinary JIT applications may also register generated operations, or discover supported operations lazily when generation is inactive. Generated member, constructor and codec operations share policies with runtime discovery. Registration does not pregenerate SQL: LINQ still passes through the common translator and query planner. The existing Compile API, released in 1.3, retains query translation while binding live invocation values. Keep its collection alive and recompile after changing the model, indexes or statistics you want it to use.

## F# queries under NativeAOT

F# ordinary lambda-to-LINQ conversion can fail inside FSharp.Core under NativeAOT, before SoloDB receives the expression. The upcoming CompileQuotation captures the whole query before that conversion, with ordinary marker-free lambdas:

```fsharp
namespace Example

open SoloDatabase
open System.Linq

type Person() =
    member val Id = 0L with get, set
    member val Name = "" with get, set

type AOTSupport = SoloDBAOT<0>

module Program =
    [<EntryPoint>]
    let main _ =
        AOTSupport.register()
        use db = new SoloDB("memory:people")
        let people = db.GetCollection<Person>()
        people.Insert(Person(Name = "Ada")) |> ignore
        let count = people.CompileQuotation(fun query -> Queryable.Count(query))
        printfn "%d" (count.Invoke())
        0
```

Keep nested Where, OrderBy and Select lambdas inside the outer CompileQuotation lambda. Existing Compile remains usable on JIT, and already constructed LINQ expressions retain their API. Put PublishAot on the consuming executable project.

Some F# union libraries require a metadata flag correction for native quotation reconstruction. The package prepares private native compiler-input copies automatically for affected unsigned libraries; original DLLs, model signatures and bodies remain unchanged. FSharp.Core is not patched. An affected signed library stops with SOLO005, while unrelated signed libraries remain supported.

Historical compatibility checks now use the exact deployed library versions and original application types to create old stores, then verify fresh copies with 1.4. The original upgrade and business assertions pass in ordinary managed, supplied-operation and selected linux-x64 NativeAOT delivery, including values, files, queries, rollback and reopen. Package-only checks also verify migration and reopen of an older database. Trim and AOT analysis warnings remain documented. These results cover the exercised contracts and platform. The complete managed regression suite also passes all 8,025 tests with no failures or skips. Publication remains a separate release decision.

## Direct JSON, with explicit ownership

The same model facts generate direct UTF-8 and UTF-16 readers and writers. Known primitive members use direct typed operations, and known arrays use indexed loops. The ordinary concrete path does not need a JsonValue tree or a whole-object prescan.

```csharp
using System;
using SoloDatabase.JsonSerializator;

Span<byte> output = Span<byte>.Empty;
int written = JsonValue.WriteJson(new[] { 1, 2, 3 }, ref output);
ReadOnlySpan<byte> json = output.Slice(0, written);
int[] values = JsonValue.ParseInto<int[]>(json);
Console.WriteLine(values.Length);
```

The returned count identifies the written prefix of the final span. Default growth allocates managed arrays; custom growth and release callbacks retain their documented ownership obligations. Explicit Parse and Serialize tree APIs remain useful. Typed JSON operations stay fixed after their first initialization.

Forward object readers convert recognized properties in input order. Each duplicate converts, so an invalid earlier occurrence fails even if a later value would be valid. Setters can run before a later malformed value or trailing input fails. Immutable constructors run after the object ends. Exceptional late runtime-type selection may replay conversion without undoing earlier effects. Tree conversion, optional wrappers, unions and directional collections retain their distinct policies.

Typed numeric conversion avoids a decimal detour for integers and floating-point values. JsonValue.Number remains decimal. F# Option uses a simple null/value format: None writes null, Some writes its payload, and null reads None. Null-bearing Some values and nested absence are not separately preserved by flat round trips. Readers also accept the Nullable-compatible HasValue/Value object form. Result keeps its union format.

Internal immediate reads consume borrowed native UTF-16 where supported, while deferred and exposed-reader paths retain owning copies. Internal document writes bind an owned character-array range without a final managed JSON string. SQLite transient binding and Unicode fallbacks still copy. Returned models, strings and arrays own their storage.

## Exact numbers in stored documents

Typed documents store Decimal and BigInteger values as canonical comparable strings inside SQLite JSONB. Their encoding preserves numerical equality and order for comparisons and indexes. Public direct JSON still writes native numeric values. Ordinary string properties stay strings, and numerical dictionary names keep their existing format. The canonical representation preserves value rather than Decimal scale bits: 1.0 and 1.00 have the same stored value.

Decimal and BigInteger queries retain exact coefficients and exponents until an operation or conversion applies its requested rounding and range rules. BigInteger values avoid a Decimal range ceiling. Decimal results retain the native Decimal domain; exact intermediates do not make every result representable. The public DecimalMath class supplies decimal square-root, logarithmic, trigonometric and related operations without first converting the operands to Double.

When an existing typed collection needs numerical migration, opening it converts its declared Decimal and BigInteger values, including nested fields and collection elements, in a transaction before returning the collection. Unrelated content remains intact. A migration failure rolls back the changes and fails collection initialization. After successful migration, stored numerical readers use the canonical representation rather than retrying legacy formats during queries.

## Filesystem changes and protected references

The filesystem exposes before/after events for file and directory headers, metadata and logical content changes. Subscribe through db.FileSystem.Events. A FileCreated event means the header was inserted, not that an upload finished. Content events describe logical byte ranges and old/new lengths; after-events remain inside the transaction and are not commit notifications.

Use the callback context for database work, and do not retain it or its borrowed adapters. Throwing, or catching a database failure inside a handler, can still veto the transaction. External effects such as console output cannot be rolled back.

Documents can now hold FileRef, DirectoryRef and their Many forms. References require existing headers and protect targets from deletion, including protecting ancestors and replacement destinations. Deleting a document removes its references while preserving files. Loaded Value is a header/metadata snapshot, not file contents or a live stream. Requery after a move for current facts.

New document-reference edges must leave affected persisted paths acyclic and at most ten hops long; existing deep or cyclic reference graphs remain readable and repairable by removal. Nontransactional saves are last-writer-wins, and failed saves require reloading before retry where documented. Explicit membership patches retain their meanings; they are not automatic merging of arbitrary read/modify/write intentions.

## Performance with the requested work intact

The measurements below describe a development build before later corrections to custom identity generator access, filesystem header parameter binding and generated SQL argument capture. Those corrections have separate correctness validation; these timings describe the earlier measured build.

The database comparison repeats the original 200,000-event workload with the private 1.4 candidate package. Both ordinary and retained calls return the same 100 complete models in the same timestamp order; every field is checked. Counts are exact and fresh, point reads use the same existing IDs, and grouping checks complete keys and totals. The source, measurement policy and raw reports are linked below.

The 1.4 column has two blocks of three samples per operation. Each displayed query selects the lower pooled median of its ordinary and retained APIs; the reports keep both populations and identify the selected API. Insertions have six samples. Index construction and preparation have two separate observations. The 1.3, LiteDB and MongoDB columns retain their original measurements; they were not rerun alongside this candidate. The current database process uses .NET 9.0.20 and sixteen logical CPUs, while the historical reports record .NET 9.0.19 and four. These are descriptive observations with different environments, not a controlled whole-engine ranking.

The separate typed JSON pair compares direct typed operations with SoloDB's explicit JsonValue tree path. UTF-8 and UTF-16 writes publish owning outputs; reads check complete values. Ordinary discovery and generated registration run separately on .NET 10.0.12, using the net6.0 library target and disabled tiered compilation only in those two processes. This pair does not measure NativeAOT throughput, System.Text.Json or Newtonsoft.Json performance.

Both routes preserve all 35 output admissions and their omissions. Across 156 matched operation cells, direct conversion is slower in eight; improvements vary by type and operation. The full report also retains sixteen direct-only cells. A small inline BigInteger matches the tree wire format, while the wide value exceeds the tree's Decimal number domain and is not an equivalent tree denominator. Maximum finite floating-point wire differences are also kept outside matched comparisons. The model below illustrates one admitted case without hiding the remaining results.

<!-- comparison-results -->

The separate file-edit rows compare the work needed to produce equal final bytes. SoloDB uses native offset writes and resizing; the retained competitor measurements read, modify and replace the complete file. They do not establish equal atomicity or sparse allocation. Managed allocations do not include SQLite native memory or MongoDB server memory.

Download the [measurement method](/benchmarks/document-databases/METHODOLOGY.md), [unchanged database runner](/benchmarks/document-databases/Program.cs), [project](/benchmarks/document-databases/DocumentDatabases.csproj), [candidate database samples](/benchmarks/document-databases/evidence/solo-1.4.json), [file-edit samples](/benchmarks/document-databases/evidence/solo-1.4-file-edits.json) and [typed JSON report](/benchmarks/typed-json/comparison.md). The [renderer](/benchmarks/document-databases/render-results.py) uses the same pooled-median and API-selection functions for the retained historical reports and this comparison. Historical articles and reports remain unchanged.

The upcoming [documentation](https://solodb.org/docs.html) supplies registration, direct JSON and filesystem recipes. The [source repository](https://github.com/Unconcurrent/SoloDB) remains the home for the library. Use the stable 1.3 package until 1.4 is published, then follow the versioned recipes for your actual deployment target.
