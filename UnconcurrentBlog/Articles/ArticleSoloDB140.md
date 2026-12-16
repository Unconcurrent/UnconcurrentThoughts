SoloDB 1.4.3 is on NuGet.

```bash
dotnet add package SoloDB --version 1.4.3
```

SoloDB is an embedded .NET document database backed by SQLite JSONB. Version 1.4 adds generated type operations for NativeAOT, direct typed JSON conversion, exact Decimal and BigInteger storage and queries, filesystem events and references to files and directories. The 1.4 series also brings full-text search and databases stored in streams or files that you supply. Version 1.4.3 fixes ordered paging, search under NativeAOT and character serialization. It also lets writers make progress during backups and compacted exports and updates the bundled SQLite to 3.54.0. The same operation policies serve ordinary JIT applications, so NativeAOT support does not create a separate database implementation.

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

The generator discovers `Person` from the typed collection use. A model chosen only at runtime needs `[SoloDBAOT]` on its declaration; `SOLO003` warnings point at those calls. Each project registers its own operations, so a library can expose an initialization method that calls its own registration. Successful repeated registration is a no-op. Wrap the call in `#if !DEBUG` to keep generation out of Debug builds, which then use runtime discovery. The generated helper assembly ships beside the application; the compiler tooling is needed only during the build.

Registration does not pregenerate SQL: LINQ still passes through the common translator and query planner. The Compile API, released in 1.3, retains query translation while binding live invocation values. Keep its collection alive and recompile after changing the model or indexes, or to use refreshed statistics.

For NativeAOT, put `PublishAot` on the executable project and publish for the target platform.

## F# queries under NativeAOT

F# ordinary lambda-to-LINQ conversion can fail inside FSharp.Core under NativeAOT, before SoloDB receives the expression. CompileQuotation captures the whole query before that conversion, with ordinary marker-free lambdas:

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
        System.Console.WriteLine(count.Invoke())
        0
```

Keep nested Where, OrderBy and Select lambdas inside the outer CompileQuotation lambda. The example prints with Console.WriteLine because formatted printfn needs generic code that NativeAOT does not produce. Sequence, ordered, scalar and client-result forms take up to three invocation arguments. Existing Compile remains usable on JIT, and already constructed LINQ expressions retain their API.

Some F# union libraries need a metadata correction before NativeAOT can rebuild their quotations. The package prepares affected unsigned libraries automatically without changing the original model libraries. If a signed library needs that preparation, publishing stops with SOLO005; other signed libraries remain supported.

## Direct JSON, with explicit ownership

The same model facts generate direct UTF-8 and UTF-16 readers and writers. Known primitive members use direct typed operations, and known arrays use indexed loops. The ordinary concrete path does not need a JsonValue tree or a whole-object prescan.

```csharp
using System;
using SoloDatabase.JsonSerializator;

Span<byte> output = Span<byte>.Empty;
int[] source = { 1, 2, 3 };
int written = JsonValue.WriteJson(ref source, ref output);
ReadOnlySpan<byte> json = output.Slice(0, written);
int[] values = JsonValue.ParseInto<int[]>(json);
Console.WriteLine(values.Length);
```

Writers take the value by `ref`, class references included, and write from the location you supply. The returned count identifies the written prefix of the final span. Default growth allocates managed arrays; custom growth and release callbacks retain their documented ownership obligations. List overloads append to an existing `IList<byte>` or `IList<char>` and return the added count. Explicit Parse and Serialize tree APIs remain useful.

Forward object readers convert recognized properties in input order. Each duplicate converts, so an invalid earlier occurrence fails even if a later value would be valid. Setters can run before a later malformed value or trailing input fails. Immutable constructors run after the object ends. Exceptional late runtime-type selection may replay conversion without undoing earlier effects. Tree conversion, optional wrappers, unions and directional collections retain their distinct policies.

Typed numeric conversion avoids a decimal detour for integers and floating-point values. JsonValue.Number remains decimal. F# Option uses a simple null/value format: None writes null, Some writes its payload, and null reads None. Null-bearing Some values and nested absence are not separately preserved by flat round trips. Readers also accept the Nullable-compatible HasValue/Value object form. Result keeps its union format.

Internal immediate reads consume borrowed native UTF-16 where supported, while deferred and exposed-reader paths retain owning copies. Internal document writes bind an owned character-array range without a final managed JSON string. SQLite transient binding and Unicode fallbacks still copy. Returned models, strings and arrays own their storage.

## Exact numbers in stored documents

Typed documents store Decimal and BigInteger values as canonical comparable strings inside SQLite JSONB. Their encoding preserves numerical equality and order for comparisons and indexes. Public direct JSON still writes native numeric values. Ordinary string properties stay strings, and numerical dictionary names keep their existing format. The canonical representation preserves value rather than Decimal scale bits: 1.0 and 1.00 have the same stored value.

Decimal and BigInteger queries retain exact coefficients and exponents until an operation or conversion applies its requested rounding and range rules. BigInteger values avoid a Decimal range ceiling. Decimal results retain the native Decimal domain; exact intermediates do not make every result representable. The public DecimalMath class supplies decimal square-root, logarithmic, trigonometric and related operations without first converting the operands to Double.

A database written by 1.3 opens with its schema changes applied automatically. Its Decimal and BigInteger fields still hold JSON numbers, and converting them is one explicit call per affected collection before those fields are read:

```csharp
using var db = new SoloDB("app.db");
db.MigrateDecimal<Invoice>("invoices");
```

Despite its name, MigrateDecimal covers BigInteger as well. It checks the first stored value of each declared numerical field and converts the model's numerical fields in one transaction, or in a savepoint when called inside one. A failure leaves the original values unchanged, and a missing collection raises KeyNotFoundException. After conversion, stored numerical reads use the canonical representation rather than retrying legacy formats during queries.

## Filesystem changes and protected references

The filesystem exposes before/after events for file and directory headers, metadata and logical content changes. Subscribe through db.FileSystem. A FileCreated event means the header was inserted, not that an upload finished. Content events describe logical byte ranges and old/new lengths; after-events remain inside the transaction and are not commit notifications.

Use the callback context for database work, and do not retain it or its borrowed adapters. Throwing, or catching a database failure inside a handler, can still veto the transaction. External effects such as console output cannot be rolled back.

Documents can now hold FileRef, DirectoryRef and their Many forms. References require existing headers and protect targets from deletion, including protecting ancestors and replacement destinations. Deleting a document removes its references while preserving files. Loaded Value is a header/metadata snapshot, not file contents or a live stream. Requery after a move for current facts.

New document-reference edges must leave affected persisted paths acyclic and at most ten hops long; existing deep or cyclic reference graphs remain readable and repairable by removal. Nontransactional saves are last-writer-wins, and failed saves require reloading before retry where documented. Explicit membership patches retain their meanings; they are not automatic merging of arbitrary read/modify/write intentions.

## Full-text search

Declare the stored string fields to search, with a weight for each. SoloDB builds the index from existing documents and maintains it in the same transaction as every insert, update and delete:

```csharp
var articles = db.GetCollection<Article>("articles");
articles.EnsureSearchIndex("text", 1, builder => {
    builder.Field(article => article.Title, 4.0, "title")
           .Field(article => article.Body, 1.0, "body");
});

var matches = articles.SearchIn("text", SearchQuery.TypeAhead("sqlite pag"))
    .Where(hit => hit.Item.Tenant == 3)
    .Take(10)
    .Select(hit => new {
        hit.Item.Id,
        hit.Score,
        Preview = hit.Snippet(article => article.Body, "[", "]", 24)
    })
    .ToArray();
```

Search runs on SQLite FTS5 and composes with ordinary LINQ filters, paging, set operations and Compile. Hits carry the original document and a score taken from SQLite's BM25 rank; Text and Snippet belong inside the database projection. Literal modes escape their input, while Fts5Syntax accepts SQLite's own query grammar. Changing a declaration needs a larger version number, and the replacement is built and backfilled before the old index is retired, in one transaction. In 1.4.3, `SearchIn` uses typed LINQ calls for the default ordering by rank and then document ID. The NativeAOT compiler can now see both calls ahead of time.

## Databases in supplied storage

SqliteStorage lets an ordinary SoloDB keep its bytes in streams or in your own implementation of five positional file operations. Collections, transactions, search and borrowed connections use the normal APIs. One use is a database kept inside another database's filesystem:

```csharp
using var tenant = new SoloDB("tenant.db");
using var main = tenant.FileSystem.OpenOrCreateAt("/articles.main");
using var log = tenant.FileSystem.OpenOrCreateAt("/articles.wal");
using var storage = SqliteStorage.Wal(main, log, leaveOpen: true,
    coordination: SqliteStorageCoordination.SingleProcessInMemory);
using var child = new SoloDB(storage);
child.GetCollection<Article>().Insert(new Article { Title = "First title" });
```

The parent's file streams write only the affected chunks; the child is not copied or reopened per update. Writable storage requires an explicit coordination choice. SingleProcessInMemory covers one process sharing the same supplied object, File coordination covers separate participants on one host, and the coordination interface is public. Keep the main image and its journal or log together across reopenings. For an ordinary database file, `new SoloDB("app.db")` remains the way to open it.

For an online backup, `BackupTo` now copies up to 128 pages at a time. SQLite releases its source read lock between batches, giving writers a chance to commit. Writes through another connection can restart the copy, so a busy database may need a quieter period to finish. For a compacted export, `VacuumTo` reads directly from a WAL database. With a rollback journal it first makes a temporary copy, so allow space for the uncompressed database.

## Performance on 200,000 events

I repeated the original 200,000-event workload with SoloDB 1.4.3 and 1.3.0, LiteDB 5.0.21 and MongoDB Community 8.3.11 through driver 3.11.2. All four columns were measured in one session on 16 December 2026, on an AMD Ryzen 9 5950X with 16 cores, under WSL2 with Ubuntu 24.04 and .NET 9.0.23, with every database, journal and MongoDB data file on tmpfs. Ordinary and retained calls return the same 100 complete models in the same timestamp order, and every field is checked. Counts are exact and fresh, point reads use the same existing IDs, and grouping checks complete keys and totals.

Each engine ran two blocks of three samples per operation, the second block in reverse engine order. Each query cell shows the lower of the ordinary and retained medians; the reports keep both populations. Insertions have six samples. Index construction and preparation have two observations.

The first page takes 2.11 ms in SoloDB 1.4.3, down from 6.87 ms in 1.3.0. The important detail is which side of the join SQLite reads first. In 1.4.2 it could scan all 200,000 documents to find the 100 on a page. Now it starts with the ordered page of IDs and fetches each document by primary key. At offset 5,000 the page takes 12.10 ms, down from 18.09 ms.

MongoDB was fastest for ten sequential pages at 38.35 ms, followed by SoloDB 1.4.3 at 46.50 ms and 1.3.0 at 72.82 ms. For ten pseudorandom pages the order changed. SoloDB 1.4.3 took 219.11 ms, 1.3.0 took 255.89 ms and MongoDB took 1,262.74 ms.

Reading the first KiB of 200 files took 5.25 ms, about half the time in 1.3.0. Uploading the files took 29.52 ms against 138.60 ms. For reads within a single chunk, SoloDB now looks up the exact file ID and chunk number. Larger reads still use an ordered range. There are also two up-front costs. Compared with 1.3.0, building the common indexes took 12% longer and preparing the seven retained queries took 51% longer.

<!-- comparison-results -->

The reports also record managed client allocations; they do not include SQLite native memory or MongoDB server memory.

The typed JSON pair compares direct typed operations with SoloDB's explicit JsonValue tree route in the same 1.4.3 package and environment, on .NET 10.0.16. Ordinary discovery and generated registration run in separate processes with tiered compilation disabled. UTF-8 and UTF-16 writes publish owning outputs, and reads check complete values. This pair does not measure NativeAOT throughput, System.Text.Json or Newtonsoft.Json performance.

Both routes cover 35 output cases. The direct route had the lower median in all 156 matched comparisons. Its time ranged from 12% to 99% of the tree route's time, with a median ratio of 44%. The closest pair was effectively a tie. The 16 direct-only results come from four values where the tree route could not produce identical JSON, one each for Single, Double, Half and BigInteger. In 1.4.3, `JsonValue.Serialize` writes a Char as its numeric UTF-16 code unit. Both routes wrote `65535` for `char.MaxValue` in UTF-8 and UTF-16. The model below is one of the matched cases.

<!-- typed-json-results -->

Download the [measurement method](/benchmarks/document-databases/METHODOLOGY.md), [database runner](/benchmarks/document-databases/Program.cs), [project](/benchmarks/document-databases/DocumentDatabases.csproj), the samples for [SoloDB 1.4.3](/benchmarks/document-databases/release-1.4/solodb-1.4.3.json), [SoloDB 1.3.0](/benchmarks/document-databases/release-1.4/solodb-1.3.0.json), [LiteDB 5.0.21](/benchmarks/document-databases/release-1.4/litedb-5.0.21.json) and [MongoDB 8.3.11](/benchmarks/document-databases/release-1.4/mongodb-8.3.11.json), and the [typed JSON report](/benchmarks/typed-json/comparison.md) with its [runner](/benchmarks/typed-json/TypedJsonComparison.cs). The [renderer](/benchmarks/document-databases/render-results.py) uses the same pooled-median and API-selection functions for the historical reports and this comparison.

The [changelog](https://github.com/Unconcurrent/SoloDB/blob/master/CHANGELOG.md) lists the 1.4.3 changes with examples, and the [documentation](https://solodb.org/docs.html) supplies registration, direct JSON, search, storage and filesystem recipes. The [source repository](https://github.com/Unconcurrent/SoloDB) remains the home for the library.
