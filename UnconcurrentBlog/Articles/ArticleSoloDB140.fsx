module internal ArticleSoloDB140

open ArticleType
open Giraffe.ViewEngine
open System
open ArticleTools

let private articleBodyMd =
    let results = IO.File.ReadAllText(IO.Path.Combine(__SOURCE_DIRECTORY__, "ArticleSoloDB140Results.md"))
    let json = results.IndexOf("### JSON against")
    IO.File.ReadAllText(IO.Path.Combine(__SOURCE_DIRECTORY__, "ArticleSoloDB140.md"))
        .Replace("<!-- comparison-results -->", results.Substring(0, json))
        .Replace("<!-- typed-json-results -->", results.Substring json)
let private body = div [_style "font-size: 18px;text-align: justify;"] [markdown articleBodyMd]

let internal staticFiles =
    let root = IO.Path.GetFullPath(IO.Path.Combine(__SOURCE_DIRECTORY__, "../../Benchmarks/DocumentDatabases"))
    let sources =
        [ "render-results.py"; "report_reduction.py"; "render_release.py" ]
        |> List.map (fun name -> IO.Path.Combine(root, name), IO.Path.Combine("benchmarks/document-databases", name))
    let reports =
        IO.Directory.EnumerateFiles(IO.Path.Combine(root, "published-reports/release-1.4"))
        |> Seq.map (fun path -> path, IO.Path.Combine("benchmarks/document-databases/release-1.4", IO.Path.GetFileName path))
        |> Seq.toList
    let typed =
        IO.Directory.EnumerateFiles(IO.Path.Combine(root, "published-reports/typed-json"))
        |> Seq.map (fun path -> path, IO.Path.Combine("benchmarks/typed-json", IO.Path.GetFileName path))
        |> Seq.toList
    sources @ reports @ typed

let internal get() = {
    Id = "SoloDB140"
    Date = DateTimeOffset(2026, 12, 16, 0, 0, 0, TimeSpan.Zero)
    Tags = ["SoloDB"; "Release"; "NativeAOT"; "JSON"; "Search"; "FileSystem"]
    Title = "SoloDB 1.4: Moving the Runtime to the Build"
    Authors = [Authors.Unconcurrent]
    Description = "SoloDB 1.4 runs under NativeAOT by learning your models at build time, and that knowledge brings direct JSON and exact numbers, with search, nested databases, file references and much faster paging beside them."
    CardImage = None
    Body = body
}
