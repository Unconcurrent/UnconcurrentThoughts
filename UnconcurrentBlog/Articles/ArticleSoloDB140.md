Up to 1.3, SoloDB learned your types the way most .NET libraries do: at runtime. It looked at a class through reflection the first time it saw it, built expression trees for reading and writing its properties, and compiled them into fast delegates on the spot. That is cheap, it is invisible, and NativeAOT takes all of it away.

A NativeAOT program has no JIT. Code that does not exist when the program is published never will. Generic code for a type nobody mentioned at build time cannot be made later, and metadata that nobody used gets trimmed away. For a document database that is not a corner case. Every document written is a type turned into JSON, every document read is JSON turned back into a type, and every query parameter is a property read. All of it was runtime work.

So 1.4 moves that knowledge to the build.

## The build knows your models

The package now carries a C# generator, an F# provider and the build integration that runs them. They find the models you use and write their operations as ordinary code, compiled with the rest of your program. Your classes stay as they are. Private models stay private, and nothing needs to become `partial`:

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

The generator saw `GetCollection<Person>` and that was enough. A model that only shows up at runtime gets `[SoloDBAOT]`, and the build tells you which calls need it.

What did not change is just as important. Queries go through the same LINQ translator and the same planner as before. The generated code replaces the runtime-built delegates and nothing else, so a JIT application and a NativeAOT one run the same database, not two implementations that slowly drift apart.

F# hit a wall of its own. When F# passes a lambda where LINQ expects an expression, FSharp.Core converts it at runtime, and under NativeAOT that conversion fails before SoloDB ever sees the query. Quotations do not have that problem, so F# gets `CompileQuotation`, which takes the whole query as a quotation and compiles it:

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

## JSON straight from your types

Once the build knows every member of a model, writing it as JSON no longer needs anything in between. The general route goes through a JsonValue tree: the object becomes a tree, and the tree becomes text. The generated code writes UTF-8 or UTF-16 directly from the object and reads it directly back:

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

Against its own tree route it won all 156 comparisons, at the median in 44% of the time. Against the two JSON libraries every .NET developer already has, the picture is the same. A typical model is written in 0.42 µs by SoloDB, 1.19 by System.Text.Json with its source generator, and 3.08 by Newtonsoft; it is read back in 1.66, 2.37 and 5.09. An array of 4,096 numbers takes SoloDB 41 µs to write, System.Text.Json 87 and Newtonsoft 254. The one case System.Text.Json wins clearly is a single long string, which it writes four times faster, and it allocates less when writing, because it rents its buffer from a pool where SoloDB grows its own. SoloDB writes its own documents the same way.

## Numbers that stay numbers

Before 1.4 a Decimal went into the document as a JSON number, and SQLite reads JSON numbers as doubles. A double holds about sixteen significant digits, which is fine for a temperature and not for money: two amounts that differed further down were equal to SQLite, in a filter, in a sort and in an index.

In 1.4 Decimal and BigInteger values are stored exactly, in a form that sorts in numerical order, so `Where`, `OrderBy` and indexes work on the real value. BigInteger is no longer squeezed through the Decimal range on the way, and a new `DecimalMath` class does square roots, logarithms and trigonometry on decimals without a trip through Double.

Databases written by 1.3 open as they are. Their existing numbers are converted with one call per collection:

```csharp
using var db = new SoloDB("app.db");
db.MigrateDecimal<Invoice>("invoices");
```

## One tenant, one database, inside another

The other half of 1.4 is about SoloDB as a building block. Take an application with many tenants. Each tenant can now have a whole SoloDB of its own, stored inside the main database's filesystem, through `SqliteStorage`:

```csharp
using var tenant = new SoloDB("tenant.db");
using var main = tenant.FileSystem.OpenOrCreateAt("/articles.main");
using var log = tenant.FileSystem.OpenOrCreateAt("/articles.wal");
using var storage = SqliteStorage.Wal(main, log, leaveOpen: true,
    coordination: SqliteStorageCoordination.SingleProcessInMemory);
using var child = new SoloDB(storage);
child.GetCollection<Article>().Insert(new Article { Title = "First title" });
```

The inner database writes only the chunks it changes, and the outer one stores them like any other file. Collections, transactions and everything below work on it exactly as they do on a file on disk. Streams work the same way, and so does anything that implements five positional file operations.

Those articles can be searched. 1.4 adds full-text search on SQLite's FTS5. You say which fields count and how much, SoloDB builds the index from the documents already there, and every insert, update and delete keeps it current in the same transaction:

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

The search is an ordinary queryable. It filters, pages and projects like any other, and the snippet is cut inside the database.

And an article can keep its attachments. Documents can now hold a `FileRef` or a `DirectoryRef`, and their `Many` forms. A file that a document points to cannot be deleted from under it, and deleting the document leaves the file in place. The filesystem also raises events before and after every change to a file or directory, inside the same transaction, so a handler can update its own documents or stop the change.

The whole thing can be backed up while it runs. `BackupTo` now copies in small batches and lets writers through between them.

## Measuring it

I ran the same 200,000-event workload as in the earlier comparisons, with SoloDB 1.4.3 next to 1.3.0, LiteDB 5.0.21 and MongoDB 8.3.11. All four ran in one session on a Ryzen 9 5950X with the data on tmpfs, and every engine had to return the same documents.

Paging is where 1.4 moved the most, and the reason is a single choice inside SQLite. To return a page, SoloDB joins the ordered page of IDs with the documents, and SQLite decides which side to read first. If it starts from the documents, it reads all 200,000 to find a hundred. 1.4.3 makes the page drive and fetches each document by its key. The first page now takes 2.11 ms, against 6.87 in 1.3. At random offsets, ten pages take 219 ms in SoloDB and 1,263 in MongoDB.

Files moved as much. Uploading 200 files takes 29.5 ms instead of 138.6, and reading their first kilobyte takes half the time it did. Editing inside a large file is up to four times as fast as in 1.3. Against LiteDB and MongoDB, which read the whole file, change it and write it back, it is fifty to several hundred times faster.

## MongoDB and LiteDB

MongoDB earns its own paragraph again. It sells itself as ACID, and a standalone server still cannot run a transaction over more than one document: even on a single machine I had to set up and initialize a replica set first. Last time the 200,000-document insert did not fit in a 2 GiB cache and died with error 388, and it still needs 4 GiB. Once it runs, it pays for being a server. A thousand point lookups take 258 ms, against 9.8 in SoloDB. Counting every document takes 27.8 ms; SoloDB answers in 0.16. Uploading the files takes 511 ms, seventeen times SoloDB's 29.5. It wins the bulk insert and the ten sequential pages, with a separate server, a replica set and four gigabytes of cache behind it.

LiteDB runs inside the application like SoloDB, so it has no server to blame. It needs 97 ms to count what SoloDB counts in 0.16, and 1.6 s for the ten pages SoloDB returns in 47 ms. Grouping 200,000 users by the first letter of their name takes it 1.24 s, and SoloDB 77 ms.

<!-- comparison-results -->

And the JSON comparison, median microseconds per operation over UTF-8, with managed bytes in brackets:

<!-- typed-json-results -->

Everything here can be run again: the [method](/benchmarks/document-databases/METHODOLOGY.md), the [runner](/benchmarks/document-databases/Program.cs) and its [project](/benchmarks/document-databases/DocumentDatabases.csproj), the samples for [SoloDB 1.4.3](/benchmarks/document-databases/release-1.4/solodb-1.4.3.json), [SoloDB 1.3.0](/benchmarks/document-databases/release-1.4/solodb-1.3.0.json), [LiteDB 5.0.21](/benchmarks/document-databases/release-1.4/litedb-5.0.21.json) and [MongoDB 8.3.11](/benchmarks/document-databases/release-1.4/mongodb-8.3.11.json), and the JSON reports [against System.Text.Json and Newtonsoft](/benchmarks/typed-json/engines.md) and [against the tree route](/benchmarks/typed-json/comparison.md) with their [runner](/benchmarks/typed-json/TypedJsonComparison.cs).

The [changelog](https://github.com/Unconcurrent/SoloDB/blob/master/CHANGELOG.md) lists every change with an example, and the [documentation](https://solodb.org/docs.html) covers each of these in depth.
