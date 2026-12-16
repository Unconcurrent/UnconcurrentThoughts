module internal ArticleSoloDB140

open ArticleType
open Giraffe.ViewEngine
open System
open ArticleTools

let private articleBodyMd =
    let results = IO.File.ReadAllText(IO.Path.Combine(__SOURCE_DIRECTORY__, "ArticleSoloDB140Results.md"))
    IO.File.ReadAllText(IO.Path.Combine(__SOURCE_DIRECTORY__, "ArticleSoloDB140.md")).Replace("<!-- comparison-results -->", results)
let private body = div [_style "font-size: 18px;text-align: justify;"] [markdown articleBodyMd]

let internal staticFiles =
    let root = IO.Path.GetFullPath(IO.Path.Combine(__SOURCE_DIRECTORY__, "../../Benchmarks/DocumentDatabases"))
    let sources =
        [ "render-results.py"; "report_reduction.py"; "render_candidate.py" ]
        |> List.map (fun name -> IO.Path.Combine(root, name), IO.Path.Combine("benchmarks/document-databases", name))
    let reports =
        [ "solo-1.4.json"; "solo-1.4-file-edits.json"; "file-edits-history.json" ]
        |> List.map (fun name -> IO.Path.Combine(root, "published-reports", name), IO.Path.Combine("benchmarks/document-databases/evidence", name))
    let typed =
        IO.Directory.EnumerateFiles(IO.Path.Combine(root, "published-reports/typed-json"))
        |> Seq.map (fun path -> path, IO.Path.Combine("benchmarks/typed-json", IO.Path.GetFileName path))
        |> Seq.toList
    sources @ reports @ typed

let internal get() = {
    Id = "SoloDB140"
    Date = DateTimeOffset(2026, 10, 14, 0, 0, 0, TimeSpan.Zero)
    Tags = ["SoloDB"; "Preview"; "NativeAOT"; "JSON"; "FileSystem"]
    Title = "Preparing SoloDB 1.4: NativeAOT, direct JSON and filesystem integration"
    Authors = [Authors.Unconcurrent]
    Description = "A preview of generated type operations, direct JSON conversion and transactional filesystem events and references, with practical usage and explicit limits."
    CardImage = None
    Body = body
}
