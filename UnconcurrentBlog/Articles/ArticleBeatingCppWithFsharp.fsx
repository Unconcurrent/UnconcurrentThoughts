module internal ArticleBeatingCppWithFsharp

open ArticleType
open Giraffe.ViewEngine
open System
open System.IO
open ArticlePreprocessor
open ArticleTools

let private articleDirectory = Path.Combine(__SOURCE_DIRECTORY__, "BeatingCppWithFsharp")

let private articleBody =
    File.ReadAllText(Path.Combine(articleDirectory, "ARTICLE.md"))
    |> stripLeadingH1
    |> collapseSoftLineBreaks

let private body =
    div [ _class "article-text"; _style "font-size: 18px; text-align: justify;" ] [
        markdown articleBody
    ]

let internal get() = {
    Id = "BeatingCppWithFsharp"
    Date = DateTimeOffset(2026, 8, 19, 0, 0, 0, TimeSpan.Zero)
    Tags = ["F#"; "Performance"; "C++"; "JIT"]
    Title = "Beating C++ with F# at Its Own Game"
    Authors = [Authors.Unconcurrent]
    Description = "How a memory-mapped F# implementation of the One Billion Row Challenge reached 1.650 seconds, beat an independent C++ version, and then met its Clang rematch."
    CardImage = None
    Body = body
}
