module Library.Display

open System
open Library.Models

let isBorrowed (b: Book) =
    match b.Status with
    | Borrowed _ -> true
    | Available -> false

let filterByStatus (mode: string) (books: Book list) : Book list =
    match mode with
    | "Available" -> books |> List.filter (isBorrowed >> not)
    | "Borrowed" -> books |> List.filter isBorrowed
    | _ -> books

let initialBooks : Book list =
    [ { Id = 1; Title = "Clean Code"; Author = "Robert C. Martin"; Genre = "Programming"; Status = Available }
      { Id = 2; Title = "The Hobbit"; Author = "J.R.R. Tolkien"; Genre = "Fantasy"; Status = Available }
      { Id = 3; Title = "Sapiens"; Author = "Yuval Noah Harari"; Genre = "History"; Status = Available } ]

// ───────────── Activity log (pure, immutable) ─────────────
type LogKind =
    | Success
    | Failed
    | Info

type LogEntry =
    { Time: DateTime
      Action: string
      Details: string
      Kind: LogKind }

let makeEntry (action: string) (details: string) (kind: LogKind) : LogEntry =
    { Time = DateTime.Now; Action = action; Details = details; Kind = kind }

/// Newest entry goes first. The old list is never modified.
let appendLog (e: LogEntry) (log: LogEntry list) : LogEntry list = e :: log

let kindText (k: LogKind) =
    match k with
    | Success -> "Success"
    | Failed -> "Failed"
    | Info -> "Info"

/// Oldest first in the file
let toCsv (log: LogEntry list) : string =
    let esc (s: string) = "\"" + s.Replace("\"", "\"\"") + "\""
    let row (e: LogEntry) =
        String.Join(",", [ esc (e.Time.ToString "yyyy-MM-dd HH:mm:ss"); esc e.Action
                           esc (kindText e.Kind); esc e.Details ])
    String.Join("\r\n", "Time,Action,Result,Details" :: (log |> List.rev |> List.map row))