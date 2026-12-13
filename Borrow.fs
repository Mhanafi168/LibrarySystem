module Library.Borrow

open System
open Library.Models

let borrowBook (id: int) (date: DateTime) (books: Book list) : Result<Book list, string> =
    match books |> List.tryFind (fun b -> b.Id = id) with
    | None -> Error "Book not found."
    | Some { Status = Borrowed d; Title = t } ->
        Error(sprintf "\"%s\" is already borrowed (since %s)." t (d.ToString "yyyy-MM-dd"))
    | Some _ ->
        books
        |> List.map (fun b -> if b.Id = id then { b with Status = Borrowed date } else b)
        |> Ok