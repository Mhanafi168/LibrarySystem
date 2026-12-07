module Library.AddBook

open System
open Library.Models

let private norm (s: string) = s.Trim().ToLowerInvariant()

let addBook (title: string) (author: string) (genre: string) (books: Book list)
    : Result<Book list, string> =
    if String.IsNullOrWhiteSpace title
       || String.IsNullOrWhiteSpace author
       || String.IsNullOrWhiteSpace genre then
        Error "Title, author and genre are all required."
    elif books |> List.exists (fun b -> norm b.Title = norm title && norm b.Author = norm author) then
        Error "This book already exists in the library."
    else
        let nextId = (books |> List.fold (fun m b -> max m b.Id) 0) + 1
        let book =
            { Id = nextId
              Title = title.Trim()
              Author = author.Trim()
              Genre = genre.Trim()
              Status = Available }
        Ok(books @ [ book ])