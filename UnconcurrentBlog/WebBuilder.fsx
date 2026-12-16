module internal WebBuilder

#if INTERACTIVE
#load "ArticleType.fsx"
#load "Articles.fsx"
#load "DefaultStyle.fsx"
#load "Rss.fsx"
#endif

open ArticleType
open Giraffe.ViewEngine
open DefaultStyle
open System.IO

let private blogName = "Unconcurrent Thoughts"

let private blogDescription =
    "Unconcurrent's blog for in-depth technical articles, interesting libraries and general programming."

let private siteUrl = "https://unconcurrent.com"

// Helper function to render a single tag
let private renderTag (tag: string) =
    span [ _class "tag" ] [ str tag ]

let private authors article =
    p [ _class "article-authors" ] [ for author in article.Authors do a (match author.Link with None -> [] | Some link -> [_href link; _target "_blank"; _rel "noopener noreferrer"]) [str author.Name] ]

let private months = [| "January"; "February"; "March"; "April"; "May"; "June"; "July"; "August"; "September"; "October"; "November"; "December" |]

let private renderArticleEntry (entry: Article) =
    let link = $"/articles/{entry.Id}.html"
    article [ _class "entry" ] [
        div [ _class "entry-text" ] [
            p [ _class "entry-meta" ] [
                time [ attr "datetime" (entry.Date.ToString "yyyy-MM-dd") ] [ strf "%i %s" entry.Date.Day months[entry.Date.Month - 1] ]
                for tag in entry.Tags do
                    span [ _class "entry-tag" ] [ str tag ]
            ]
            h2 [ _class "entry-title" ] [ a [ _href link ] [ str entry.Title ] ]
            p [ _class "entry-description" ] [ str entry.Description ]
        ]
        match entry.CardImage with
        | Some image ->
            a [ _href link; _class "entry-image"; attr "tabindex" "-1"; attr "aria-hidden" "true" ] [
                img [ _src image; _alt ""; attr "loading" "lazy" ]
            ]
        | None -> ()
    ]

let private renderArticleList (articles: Article list) =
    div [ _class "entries" ] [
        for year, articles in articles |> List.groupBy (fun article -> article.Date.Year) do
            section [ _class "year" ] [
                h2 [ _class "year-title" ] [ str (string year) ]
                yield! articles |> List.map renderArticleEntry
            ]
    ]

let private page (fileName: string) headItems bodyItems = 
    fileName, html [ _lang "en" ] [
        head [] [
            yield! defaultMetas
            link [
                attr "rel" "alternate"
                attr "type" "application/rss+xml"
                attr "title" blogName
                attr "href" "/rss.xml"
            ]
            yield! headItems
        ]
        body [] [
             // Navigation
            nav [] [
                div [ _class "container nav-container" ] [
                    a [ _href "/index.html"; _class "logo" ] [
                        str "Unconcurrent "
                        span [] [ str "Thoughts" ]
                    ]
                ]
            ]
            yield! bodyItems

            // Footer
            footer [] [
                div [ _class "container footer-content" ] [
                    p [ _class "copyright" ] [ strf "© %i Unconcurrent" System.DateTime.Now.Year; ]

                    div [ _class "footer-links" ] [
                        a [ _href "https://github.com/Unconcurrent/UnconcurrentThoughts/discussions/2"; _target "_blank"; _rel "noopener"] [ str "GitHub discussions page" ]
                    ]

                    div [ _class "footer-links" ] [
                        a [_href "/LICENSE.html"] [str "Terms of Use"]
                    ]

                    div [ _class "footer-links" ] [
                        a [ _href "/rss.xml" ] [ str "RSS" ]
                    ]
                ]
            ]
        ]
    ]


let private renderArticle (article: Article) =
    page $"{article.Id}.html" [
        meta [ _name "description"; _content article.Description ]
        title [] [str article.Title]
    ] [
        header [] [
            div [ _class "container" ] [
                h1 [ _class "welcome-title" ] [ str article.Title ]
                div [_style "display: flex; flex-wrap: wrap; margin-bottom: 0.5rem; justify-content: space-evenly;"] [
                    div [ _class "article-tags" ] (article.Tags |> List.map renderTag)
                    authors article
                ]
            ]
        ]
        main [] [
            div [ _class "container"; _style "width: 100%;" ] [
                article.Body
            ]
        ]
    ]


let internal pages = [
    let directory (name: string) (pages: (string * XmlNode) list) = pages |> List.map(fun (fileName, p) -> $"{name}/{fileName}", p)

    page "index.html" [
        meta [ _name "description"; _content blogDescription ]
        title [] [ str blogName ]
    ] [
        // Header
        header [] [
            div [ _class "container" ] [
                p [ _class "blog-description" ] [
                    str "This is my blog for in-depth technical articles, interesting libraries and general programming."
                ]
            ]
        ]

        // Main Content
        main [] [
            div [ _class "container" ] [
                renderArticleList Articles.allArticles
            ]
        ]
    ]

    let licenseMd = File.ReadAllText (Path.Combine(__SOURCE_DIRECTORY__, "..", "LICENSE.md"))
    page "LICENSE.html" [
        meta [ _name "description"; _content "Legal information for Unconcurrent Thoughts." ]
        title [] [ str "Legal - Unconcurrent Thoughts" ]
    ] [
        main [] [
            div [ _class "container" ] [
                article [ _style "max-width: 800px; margin: 0 auto; font-size: 18px; text-align: justify;" ] [
                    h1 [] [ str "Legal" ]

                    ArticleTools.markdown licenseMd

                    h2 [] [ str "Font License" ]
                    p [] [
                        str "This website uses "
                        strong [] [ str "Slabo 27px" ]
                        str " (Copyright © 2013, Tiro Typeworks Ltd), licensed under the "
                        a [ _href "https://openfontlicense.org"; _target "_blank"; _rel "noopener" ] [ str "SIL Open Font License, Version 1.1" ]
                        str "."
                    ]
                ]
            ]
        ]
    ]

    yield! directory "articles" [
        yield! Articles.allArticles |> List.map renderArticle
    ]
]

let private copyFile fileName sourceDir destDir =
    let s = Path.Combine (sourceDir,fileName)
    let d = Path.Combine (destDir,fileName)

    File.Copy(s, d)

let readerWebsiteInto (dirPath: string) =
    let writeTextFile (fileName: string) (text: string) =
        let filePath = Path.Combine (dirPath, fileName)
        let fileDir = Path.GetDirectoryName filePath
        if not (Directory.Exists fileDir) then
            ignore (Directory.CreateDirectory fileDir)

        if File.Exists filePath then
            failwithf "Rendered file already exists: %s" filePath

        File.WriteAllText(filePath, text)

    let writePage fileName page =
        page
        |> RenderView.AsString.htmlDocument
        |> writeTextFile fileName

    for (fileName, page) in pages do
        writePage fileName page

    Rss.render siteUrl blogName blogDescription Articles.allArticles
    |> writeTextFile "rss.xml"

    for sourcePath, relativeDestination in Articles.staticFiles do
        let destination = Path.Combine(dirPath, relativeDestination)
        let destinationDirectory = Path.GetDirectoryName destination
        if not (Directory.Exists destinationDirectory) then
            ignore (Directory.CreateDirectory destinationDirectory)
        File.Copy(sourcePath, destination)

    let filePath = Path.Combine (dirPath, "fonts/Slabo27px-Regular.ttf")
    let fileDir = Path.GetDirectoryName filePath
    if not (Directory.Exists fileDir) then
        ignore (Directory.CreateDirectory fileDir)

    File.Copy (Path.Combine(__SOURCE_DIRECTORY__, "fonts", "Slabo27px-Regular.ttf"), filePath)
