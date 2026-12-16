module internal Articles

#if INTERACTIVE
#load "Authors.fsx"
#load "ArticleTools.fsx"
#load "ArticlePreprocessor.fsx"
#load "Articles/ArticleHowLongToLose.fsx"
#load "Articles/ArticleVictoryConfirmed.fsx"
#load "Articles/ArticleRepairDrone.fsx"
#load "Articles/ArticleBeatingCppWithFsharp.fsx"
#load "Articles/ArticleCommonUndergroundII.fsx"
#load "Articles/ArticleCommonUnderground.fsx"
#load "Articles/ArticleTypeProvider.fsx"
#load "Articles/ArticleSoloDBvsLiteDBAndMongoDB.fsx"
#load "Articles/ArticleSoloDB140.fsx"
#load "Articles/ArticleSoloDB120.fsx"
#load "Articles/ArticleSoloDB110.fsx"
#load "Articles/ArticleSoloDBvsLiteDB.fsx"
#load "Articles/ArticleSoloDBOrg.fsx"
#load "Articles/ArticleSoloDB100.fsx"
#endif

let private articles = [
    ArticleHowLongToLose.get()
    ArticleVictoryConfirmed.get()
    ArticleRepairDrone.get()
    ArticleSoloDB140.get()
    ArticleSoloDBvsLiteDBAndMongoDB.get()
    ArticleBeatingCppWithFsharp.get()
    ArticleCommonUndergroundII.get()
    ArticleCommonUnderground.get()
    ArticleSoloDB120.get()
    ArticleSoloDB110.get()
    ArticleSoloDB100.get()
    ArticleSoloDBOrg.get()
    ArticleSoloDBvsLiteDB.get()
    ArticleTypeProvider.get()
]

let internal allArticles = articles |> List.sortByDescending (fun article -> article.Date)

let internal staticFiles = [
    yield! ArticleCommonUnderground.staticFiles
    yield! ArticleSoloDBvsLiteDBAndMongoDB.staticFiles
    yield! ArticleSoloDB140.staticFiles
    yield! ArticleRepairDrone.staticFiles
    yield! ArticleVictoryConfirmed.staticFiles
    yield! ArticleHowLongToLose.staticFiles
]
