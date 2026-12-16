module internal ArticleType

#if INTERACTIVE
#load "Authors.fsx"
#endif

open Giraffe.ViewEngine
open System
open Authors


// Article type to represent blog posts
type Article = {
    Id: string
    Date: DateTimeOffset
    Tags: string list
    Title: string
    Authors: Author list
    Description: string
    /// The picture of the article in listings, as a path under the site root.
    CardImage: string option
    Body: XmlNode
}