module internal ArticleRepairDrone

open ArticleType
open System
open System.IO
open ArticlePreprocessor

let get () = {
    Id = "RepairDrone"
    Date = DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero)
    Tags = ["AI agents"; "LLMs"; "Simulation"; "Claude vs GPT"]
    Title = "A Repair Drone Finished the War"
    Authors = [Authors.Unconcurrent]
    Description = "Two GPT governors against two Claude governors on a hex map, for seven hours. Claude destroyed seven capitals in ten cycles. Then it lost to five machines and a notebook."
    Body = illustratedEssay (Path.Combine(__SOURCE_DIRECTORY__, "RepairDrone"))
}
