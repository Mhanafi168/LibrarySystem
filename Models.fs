module Library.Models

open System

type BookStatus =
    | Available
    | Borrowed of borrowDate: DateTime

type Book =
    { Id: int
      Title: string
      Author: string
      Genre: string
      Status: BookStatus }