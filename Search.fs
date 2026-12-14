module Library.Search

open System
open Library.Models

let searchByTitle (query: string) (books: Book list) : Book list =
    if String.IsNullOrWhiteSpace query then books
    else books |> List.filter (fun b -> b.Title.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
    