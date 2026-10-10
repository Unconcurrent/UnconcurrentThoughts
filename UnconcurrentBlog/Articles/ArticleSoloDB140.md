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

Earlier package-backed checks covered JIT and linux-x64 NativeAOT. Full and native validation of the current numerical changes remains unfinished. These checks do not promise every query, every native platform, warning-free publication or application-wide zero reflection.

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

## Performance without a blanket promise

A bounded comparison on .NET 10 used actual System.Text.Json generated serialization and metadata readers, and Newtonsoft.Json 13.0.4 with reused contracts. The bounded workload separates reads and writes and includes owned output publication and required transcoding. ASCII outputs match; escape-rich encoders differ and are qualified.

Shared token and ASCII/string-output corrections reduced large-array read allocation and improved some string operations. Array timing remained mixed and near baseline; System.Text.Json was faster in many cells. These are warm workload observations, not a universal fastest-serializer, allocation-free or cold-start claim. Newtonsoft native support was not established and is not presented as an equivalent native comparison.

The upcoming [documentation](https://solodb.org/docs.html) supplies registration, direct JSON and filesystem recipes. The [source repository](https://github.com/Unconcurrent/SoloDB) remains the home for the library. Use the stable 1.3 package until 1.4 is published, then follow the versioned recipes for your actual deployment target.
