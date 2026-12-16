module internal ArticleSoloDBvsLiteDBAndMongoDB

open ArticleType
open Giraffe.ViewEngine
open System
open System.IO
open ArticlePreprocessor
open ArticleTools

let private articleBody =
    File.ReadAllText(Path.Combine(__SOURCE_DIRECTORY__, "ArticleSoloDBvsLiteDBAndMongoDB.md"))
    |> stripLeadingH1
    |> collapseSoftLineBreaks

let private body =
    div [ _class "article-text"; _style "font-size: 18px; text-align: justify;" ] [
        markdown articleBody
    ]

let internal staticFiles =
    let root = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, "../../Benchmarks/DocumentDatabases"))
    let sources =
        [ "Program.cs"; "DocumentDatabases.csproj"; "METHODOLOGY.md" ]
        |> List.map (fun name -> Path.Combine(root, name), Path.Combine("benchmarks/document-databases", name))
    let reports =
        [ "solo.json"; "lite.json"; "mongo.json" ]
        |> List.map (fun name ->
            Path.Combine(root, "published-reports", name),
            Path.Combine("benchmarks/document-databases/evidence", name))
    sources @ reports

let internal get() = {
    Id = "SoloDBvsLiteDBAndMongoDB"
    Date = DateTimeOffset(2026, 9, 16, 0, 0, 0, TimeSpan.Zero)
    Tags = ["SoloDB"; "LiteDB"; "MongoDB"; "Benchmark"; "Performance"]
    Title = "SoloDB vs LiteDB vs MongoDB"
    Authors = [Authors.Unconcurrent]
    Description = "Three document databases from C#: ordinary and optimized queries, 200,000 events, native updates, file storage, and checked results."
    CardImage = None
    Body = body
}
