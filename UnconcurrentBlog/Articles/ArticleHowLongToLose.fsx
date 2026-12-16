module internal ArticleHowLongToLose

open ArticleType
open System
open System.IO
open ArticlePreprocessor

let internal staticFiles = [
    Path.Combine(__SOURCE_DIRECTORY__, "HowLongToLose", "board.svg"), Path.Combine("articles", "how-long-to-lose", "board.svg")
]

let get () = {
    Id = "HowLongToLose"
    Date = DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.Zero)
    Tags = ["AI agents"; "LLMs"; "Simulation"; "Human vs GPT"]
    Title = "How Long Would It Take Me to Lose?"
    Authors = [Authors.Unconcurrent]
    Description = "I played my own simulation against two GPT governors. They beat me at everything the game measures, and nine closings after I attacked they had surrendered every Command Center."
    CardImage = Some "/articles/how-long-to-lose/board.svg"
    Body = illustratedEssay (Path.Combine(__SOURCE_DIRECTORY__, "HowLongToLose"))
}
