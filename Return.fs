module Library.Return

open Library.Models

let returnBook (bookId: int) (books: Book list) : Result<Book list, string> =
    match books |> List.tryFind (fun b -> b.Id = bookId) with
    | None -> Error $"No book with ID {bookId} exists."
    | Some book when book.Status = Available -> Error $"'{book.Title}' is not currently borrowed."
    | Some _ ->
        books
        |> List.map (fun b -> if b.Id = bookId then { b with Status = Available } else b)
        |> Ok
