module internal ArticleSoloDB140

open ArticleType
open Giraffe.ViewEngine
open System
open ArticleTools

let private articleBodyMd = IO.File.ReadAllText(IO.Path.Combine(__SOURCE_DIRECTORY__, "ArticleSoloDB140.md"))
let private body = div [_style "font-size: 18px;text-align: justify;"] [markdown articleBodyMd]

let internal get() = {
    Id = "SoloDB140"
    Date = DateTimeOffset(2026, 10, 6, 0, 0, 0, TimeSpan.Zero)
    Tags = ["SoloDB"; "Preview"; "NativeAOT"; "JSON"; "FileSystem"]
    Title = "Preparing SoloDB 1.4: NativeAOT, direct JSON and filesystem integration"
    Authors = [Authors.Unconcurrent]
    Description = "A preview of generated type operations, direct JSON conversion and transactional filesystem events and references, with practical usage and explicit limits."
    Body = body
}
