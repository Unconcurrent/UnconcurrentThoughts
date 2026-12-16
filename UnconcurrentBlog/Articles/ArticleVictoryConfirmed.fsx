module internal ArticleVictoryConfirmed

open ArticleType
open System
open System.IO
open ArticlePreprocessor

let internal staticFiles = [
    Path.Combine(__SOURCE_DIRECTORY__, "VictoryConfirmed", "board.svg"), Path.Combine("articles", "victory-confirmed", "board.svg")
]

let get () = {
    Id = "VictoryConfirmed"
    Date = DateTimeOffset(2026, 12, 8, 0, 0, 0, TimeSpan.Zero)
    Tags = ["AI agents"; "LLMs"; "Simulation"; "Qwen vs SubQ"]
    Title = "Victory Confirmed on My Interface Too"
    Authors = [Authors.Unconcurrent]
    Description = "Two Qwen governors won a war in my simulation, declared victory fifteen cycles early, and then remembered an enemy that never existed. The losers told the truth the whole time."
    CardImage = Some "/articles/victory-confirmed/board.svg"
    Body = illustratedEssay (Path.Combine(__SOURCE_DIRECTORY__, "VictoryConfirmed"))
}
