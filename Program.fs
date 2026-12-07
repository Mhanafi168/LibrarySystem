module Program

open System
open System.Windows.Forms

[<STAThread>]
[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.Run(Library.UI.buildForm ())
    0
    