module Library.UI

open System
open System.Drawing
open System.IO
open System.Text
open System.Windows.Forms
open Library.Models
open Library.AddBook
open Library.Search
open Library.Borrow
open Library.Return
open Library.Display

// ═══════════════════════════════════════════════
// MEMBER 1: Theme (palette, fonts, cards, page helper, table style)
// ═══════════════════════════════════════════════
module Theme =
    // ---- palette ----
    let sidebar = Color.FromArgb(17, 28, 58)
    let sidebarHover = Color.FromArgb(32, 46, 84)
    let sidebarActive = Color.FromArgb(45, 66, 125)
    let sidebarText = Color.FromArgb(170, 184, 214)
    let accent = Color.FromArgb(37, 99, 235)
    let accentSoft = Color.FromArgb(219, 234, 254)
    let bg = Color.FromArgb(241, 245, 249)
    let border = Color.FromArgb(226, 232, 240)
    let headerBg = Color.FromArgb(248, 250, 252)
    let ink = Color.FromArgb(15, 23, 42)
    let muted = Color.FromArgb(100, 116, 139)
    let blue = accent
    let green = Color.FromArgb(22, 163, 74)
    let orange = Color.FromArgb(234, 88, 12)
    let red = Color.FromArgb(220, 38, 38)
    let grey = Color.FromArgb(203, 213, 225)
    let greenSoft = Color.FromArgb(240, 253, 244)
    let redSoft = Color.FromArgb(254, 242, 242)
    let blueSoft = Color.FromArgb(239, 246, 255)

    let kindBack (k: LogKind) =
        match k with
        | Success -> greenSoft
        | Failed -> redSoft
        | Info -> blueSoft

    // ---- fonts ----
    let font (size: float32) (style: FontStyle) = new Font("Segoe UI", size, style)
    let fontBody = font 10.0f FontStyle.Regular
    let fontBold = font 10.0f FontStyle.Bold
    let fontSmall = font 9.0f FontStyle.Regular
    let fontTitle = new Font("Segoe UI Semibold", 20.0f)
    let fontSemi = new Font("Segoe UI Semibold", 11.5f)

    // ---- small controls ----
    let mkLabel (caption: string) =
        new Label(Text = caption, AutoSize = true, Font = fontBody, ForeColor = ink, Margin = Padding(8, 8, 2, 3))

    let mkBox (w: int) =
        new TextBox(Width = w, Font = fontBody, BorderStyle = BorderStyle.FixedSingle)

    let mkBtn (caption: string) (w: int) (h: int) (c: Color) =
        let b = new Button(Text = caption, Width = w, Height = h, Margin = Padding(0, 0, 10, 0))
        b.FlatStyle <- FlatStyle.Flat
        b.FlatAppearance.BorderSize <- 0
        b.FlatAppearance.MouseOverBackColor <- ControlPaint.Light(c, 0.15f)
        b.BackColor <- c
        b.ForeColor <- Color.White
        b.Cursor <- Cursors.Hand
        b.Font <- fontBold
        b

    let mkFlow () =
        new FlowLayoutPanel(Dock = DockStyle.Fill, WrapContents = false,
                            FlowDirection = FlowDirection.LeftToRight, BackColor = Color.White)

    let setBtn (b: Button) (enabled: bool) (c: Color) =
        b.Enabled <- enabled
        b.BackColor <- if enabled then c else grey
        b.ForeColor <- if enabled then Color.White else muted

    /// A caption on top of a control (used in every form row)
    let field (caption: string) (c: Control) : Control =
        let p = new FlowLayoutPanel(FlowDirection = FlowDirection.TopDown, WrapContents = false,
                                    AutoSize = true, Margin = Padding(0, 0, 14, 0), BackColor = Color.White)
        let l = new Label(Text = caption, AutoSize = true, ForeColor = muted, Font = fontSmall,
                          Margin = Padding(2, 0, 0, 3))
        c.Margin <- Padding(0)
        p.Controls.Add l
        p.Controls.Add c
        p :> Control

    /// Thin border around a panel
    let withBorder (p: Panel) : Panel =
        p.Paint.Add(fun e ->
            use pen = new Pen(border)
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1))
        p.Resize.Add(fun _ -> p.Invalidate())
        p

    /// White card with an optional title. Pass "" for no title.
    let mkCard (title: string) (body: Control) : Control =
        let card = new Panel(Dock = DockStyle.Fill, BackColor = Color.White,
                             Padding = Padding(18, 12, 18, 12), Margin = Padding(0, 0, 0, 12))
        withBorder card |> ignore
        let inner = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.White)
        inner.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        inner.RowStyles.Add(RowStyle(SizeType.Absolute, (if title = "" then 0.0f else 30.0f))) |> ignore
        inner.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
        let lbl =
            new Label(Text = title, Dock = DockStyle.Fill, Font = fontSemi, ForeColor = ink,
                      TextAlign = ContentAlignment.MiddleLeft)
        inner.Controls.Add(lbl, 0, 0)
        body.Dock <- DockStyle.Fill
        inner.Controls.Add(body, 0, 1)
        card.Controls.Add inner
        card :> Control

    /// A page = big title + subtitle + content
    let mkPage (title: string) (subtitle: string) (content: Control) : Control =
        let page = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                                        BackColor = bg, Padding = Padding(26, 16, 26, 4))
        page.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        page.RowStyles.Add(RowStyle(SizeType.Absolute, 74.0f)) |> ignore
        page.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
        let head = new Panel(Dock = DockStyle.Fill, BackColor = bg)
        let lblS =
            new Label(Text = subtitle, Dock = DockStyle.Fill, Font = fontBody, ForeColor = muted,
                      TextAlign = ContentAlignment.TopLeft)
        let lblT =
            new Label(Text = title, Dock = DockStyle.Top, Height = 40, Font = fontTitle, ForeColor = ink,
                      TextAlign = ContentAlignment.BottomLeft)
        head.Controls.Add lblS    // Fill goes first, then the Top label
        head.Controls.Add lblT
        content.Dock <- DockStyle.Fill
        page.Controls.Add(head, 0, 0)
        page.Controls.Add(content, 0, 1)
        page :> Control

    /// Modern look for every table: custom header, tall rows, no grid, soft selection
    let styleList (lv: ListView) =
        lv.OwnerDraw <- true
        lv.GridLines <- false
        lv.BorderStyle <- BorderStyle.None
        lv.BackColor <- Color.White
        lv.Font <- fontBody
        lv.SmallImageList <- new ImageList(ImageSize = Size(1, 38))
        let headerFont = font 9.5f FontStyle.Bold
        let flags =
            TextFormatFlags.VerticalCenter ||| TextFormatFlags.Left
            ||| TextFormatFlags.EndEllipsis ||| TextFormatFlags.NoPrefix

        lv.DrawColumnHeader.Add(fun e ->
            use b = new SolidBrush(headerBg)
            e.Graphics.FillRectangle(b, e.Bounds)
            use pen = new Pen(border)
            e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
            let r = Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height)
            TextRenderer.DrawText(e.Graphics, e.Header.Text, headerFont, r, muted, flags))

        lv.DrawItem.Add(fun _ -> ())   // everything is drawn cell by cell below

        lv.DrawSubItem.Add(fun e ->
            let back = if e.Item.Selected then accentSoft else e.Item.BackColor
            use b = new SolidBrush(back)
            e.Graphics.FillRectangle(b, e.Bounds)
            use pen = new Pen(border)
            e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
            let r = Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height)
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.SubItem.Font, r, e.SubItem.ForeColor, flags))


// ═══════════════════════════════════════════════
// MEMBER 1: Sidebar (navigation)
// ═══════════════════════════════════════════════
module Sidebar =
    open Theme

    type Parts =
        { Root: Control
          Navigated: IEvent<string>            // "Dashboard" | "Books" | "Log"
          SetActive: string -> unit
          SetBadge: string -> int -> unit }    // shows a counter on a button

    let create () : Parts =
        let nav = new Event<string>()
        let items =
            [ ("Dashboard", "◈   Dashboard")
              ("Books", "▤   Books")
              ("Log", "◷   Activity Log") ]
        let baseText = Map.ofList items

        let navFont = font 11.0f FontStyle.Regular
        let navFontActive = font 11.0f FontStyle.Bold

        let buttons =
            items
            |> List.map (fun (key, caption) ->
                let b =
                    new Button(Text = caption, Width = 230, Height = 50, FlatStyle = FlatStyle.Flat,
                               TextAlign = ContentAlignment.MiddleLeft, Padding = Padding(22, 0, 0, 0),
                               Margin = Padding(0), Cursor = Cursors.Hand)
                b.FlatAppearance.BorderSize <- 0
                b.FlatAppearance.MouseOverBackColor <- sidebarHover
                b.FlatAppearance.MouseDownBackColor <- sidebarActive
                b.BackColor <- sidebar
                b.ForeColor <- sidebarText
                b.Font <- navFont
                b.Click.Add(fun _ -> nav.Trigger key)
                (key, b))

        let setActive (key: string) =
            for (k, b) in buttons do
                let active = (k = key)
                b.BackColor <- (if active then sidebarActive else sidebar)
                b.ForeColor <- (if active then Color.White else sidebarText)
                b.Font <- (if active then navFontActive else navFont)

        let setBadge (key: string) (n: int) =
            for (k, b) in buttons do
                if k = key then
                    b.Text <- (if n > 0 then sprintf "%s   (%d)" baseText.[k] n else baseText.[k])

        // brand block at the top
        let brand = new Panel(Dock = DockStyle.Fill, BackColor = sidebar)
        let lblSub =
            new Label(Text = "MANAGEMENT SYSTEM", Dock = DockStyle.Fill, Font = font 8.5f FontStyle.Bold,
                      ForeColor = sidebarText, Padding = Padding(24, 0, 0, 0))
        let lblName =
            new Label(Text = "Library", Dock = DockStyle.Top, Height = 54, Font = new Font("Segoe UI Semibold", 22.0f),
                      ForeColor = Color.White, TextAlign = ContentAlignment.BottomLeft, Padding = Padding(22, 0, 0, 0))
        brand.Controls.Add lblSub
        brand.Controls.Add lblName

        // navigation buttons
        let navFlow =
            new FlowLayoutPanel(Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
                                WrapContents = false, BackColor = sidebar, Padding = Padding(0, 8, 0, 0))
        navFlow.Controls.AddRange(buttons |> List.map (fun (_, b) -> b :> Control) |> Array.ofList)

        let footer =
            new Label(Text = "F# · Windows Forms", Dock = DockStyle.Fill, Font = fontSmall,
                      ForeColor = sidebarText, TextAlign = ContentAlignment.MiddleLeft,
                      Padding = Padding(24, 0, 0, 0), BackColor = sidebar)

        let root = new TableLayoutPanel(Dock = DockStyle.Left, Width = 230, ColumnCount = 1, RowCount = 3,
                                        BackColor = sidebar, Margin = Padding(0))
        root.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        root.RowStyles.Add(RowStyle(SizeType.Absolute, 96.0f)) |> ignore
        root.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
        root.RowStyles.Add(RowStyle(SizeType.Absolute, 52.0f)) |> ignore
        root.Controls.Add(brand, 0, 0)
        root.Controls.Add(navFlow, 0, 1)
        root.Controls.Add(footer, 0, 2)

        { Root = root :> Control
          Navigated = nav.Publish
          SetActive = setActive
          SetBadge = setBadge }


// ═══════════════════════════════════════════════
// MEMBER 2: "Add a new book" card
// ═══════════════════════════════════════════════
module AddBookPanel =
    open Theme

    type Parts =
        { Root: Control
          Added: IEvent<string * string * string>   // title, author, genre
          Clear: unit -> unit }

    let create () : Parts =
        let added = new Event<string * string * string>()

        let txtTitle = mkBox 240
        let txtAuthor = mkBox 200
        let cmbGenre = new ComboBox(Width = 160, Font = fontBody, DropDownStyle = ComboBoxStyle.DropDown)
        cmbGenre.Items.AddRange [| box "Programming"; box "Fantasy"; box "History"; box "Science"
                                   box "Fiction"; box "Biography"; box "Self-help"; box "Other" |]
        let btnAdd = mkBtn "+  Add Book" 130 28 blue

        let flow = mkFlow ()
        flow.Controls.AddRange [| field "Title" txtTitle
                                  field "Author" txtAuthor
                                  field "Genre" cmbGenre
                                  field " " btnAdd |]

        let submit () = added.Trigger((txtTitle.Text, txtAuthor.Text, cmbGenre.Text))

        btnAdd.Click.Add(fun _ -> submit ())
        for c in [ txtTitle :> Control; txtAuthor; cmbGenre ] do
            c.KeyDown.Add(fun e ->
                if e.KeyCode = Keys.Enter then
                    e.SuppressKeyPress <- true
                    submit ())

        let clear () =
            txtTitle.Clear()
            txtAuthor.Clear()
            cmbGenre.Text <- ""
            txtTitle.Focus() |> ignore

        { Root = mkCard "Add a new book" flow; Added = added.Publish; Clear = clear }


// ═══════════════════════════════════════════════
// MEMBER 3: Search & filter bar
// ═══════════════════════════════════════════════
module SearchPanel =
    open Theme

    type Parts =
        { Root: Control
          Changed: IEvent<unit>          // fires when the query or filter changes
          Query: unit -> string
          Filter: unit -> string
          Reset: unit -> unit
          SetShown: string -> unit }

    let create () : Parts =
        let changed = new Event<unit>()

        let txtSearch = mkBox 280
        txtSearch.PlaceholderText <- "Type a book title..."
        let cmbFilter = new ComboBox(Width = 140, Font = fontBody, DropDownStyle = ComboBoxStyle.DropDownList)
        cmbFilter.Items.AddRange [| box "All"; box "Available"; box "Borrowed" |]
        cmbFilter.SelectedIndex <- 0
        let btnSearch = mkBtn "Search" 100 28 blue
        let btnClear = mkBtn "Show All" 100 28 grey
        btnClear.ForeColor <- ink
        let lblShown =
            new Label(Text = "", AutoSize = true, Font = fontBody, ForeColor = muted, Margin = Padding(8, 5, 0, 0))

        let flow = mkFlow ()
        flow.Controls.AddRange [| field "Search by title" txtSearch
                                  field "Status" cmbFilter
                                  field " " btnSearch
                                  field " " btnClear
                                  field " " lblShown |]

        let reset () =
            txtSearch.Clear()
            cmbFilter.SelectedIndex <- 0

        btnSearch.Click.Add(fun _ -> changed.Trigger())
        btnClear.Click.Add(fun _ ->
            reset ()
            changed.Trigger())
        txtSearch.TextChanged.Add(fun _ -> changed.Trigger())
        cmbFilter.SelectedIndexChanged.Add(fun _ -> changed.Trigger())

        { Root = mkCard "" flow
          Changed = changed.Publish
          Query = fun () -> txtSearch.Text
          Filter = fun () -> cmbFilter.Text
          Reset = reset
          SetShown = fun s -> lblShown.Text <- s }


// ═══════════════════════════════════════════════
// MEMBER 4: Borrow button
// ═══════════════════════════════════════════════
module BorrowPanel =
    open Theme

    type Parts =
        { Root: Control
          Clicked: IEvent<unit>
          Update: Book option -> unit }   // enabled only if the selected book is available

    let create () : Parts =
        let clicked = new Event<unit>()
        let btn = mkBtn "Borrow Selected" 180 40 green
        setBtn btn false green
        btn.Click.Add(fun _ -> clicked.Trigger())

        let update (selected: Book option) =
            let canBorrow =
                match selected with
                | Some b -> not (isBorrowed b)
                | None -> false
            setBtn btn canBorrow green

        { Root = btn :> Control; Clicked = clicked.Publish; Update = update }


// ═══════════════════════════════════════════════
// MEMBER 5: Return button + Delete button
// ═══════════════════════════════════════════════
module ReturnPanel =
    open Theme

    type Parts =
        { Root: Control
          Clicked: IEvent<unit>
          Update: Book option -> unit }   // enabled only if the selected book is borrowed

    let create () : Parts =
        let clicked = new Event<unit>()
        let btn = mkBtn "Return Selected" 180 40 orange
        setBtn btn false orange
        btn.Click.Add(fun _ -> clicked.Trigger())

        let update (selected: Book option) =
            let canReturn =
                match selected with
                | Some b -> isBorrowed b
                | None -> false
            setBtn btn canReturn orange

        { Root = btn :> Control; Clicked = clicked.Publish; Update = update }

module DeletePanel =
    open Theme

    type Parts =
        { Root: Control
          Clicked: IEvent<unit>
          Update: Book option -> unit }   // enabled only if the selected book is available

    let create () : Parts =
        let clicked = new Event<unit>()
        let btn = mkBtn "Delete Selected" 180 40 red
        setBtn btn false red
        btn.Click.Add(fun _ -> clicked.Trigger())

        let update (selected: Book option) =
            let canDelete =
                match selected with
                | Some b -> not (isBorrowed b)
                | None -> false
            setBtn btn canDelete red

        { Root = btn :> Control; Clicked = clicked.Publish; Update = update }


// ═══════════════════════════════════════════════
// MEMBER 6: Books table
// ═══════════════════════════════════════════════
module BookListView =
    open Theme

    type Parts =
        { Root: Control
          Show: Book list -> unit
          SelectedId: unit -> int option
          SelectionChanged: IEvent<unit>
          DeletePressed: IEvent<unit> }

    let create () : Parts =
        let selChanged = new Event<unit>()
        let deletePressed = new Event<unit>()

        let lv =
            new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                         MultiSelect = false, HideSelection = false)
        lv.Columns.Add("ID", 60) |> ignore
        lv.Columns.Add("Title", 260) |> ignore
        lv.Columns.Add("Author", 200) |> ignore
        lv.Columns.Add("Genre", 140) |> ignore
        lv.Columns.Add("Status", 110) |> ignore
        lv.Columns.Add("Borrow Date", 150) |> ignore
        styleList lv

        // The Title column takes the remaining width when the window is resized
        let fitColumns () =
            let rest = lv.ClientSize.Width - (60 + 200 + 140 + 110 + 150)
            lv.Columns.[1].Width <- max 160 rest

        let selectedId () =
            if lv.SelectedItems.Count = 0 then None
            else Some(unbox<int> lv.SelectedItems.[0].Tag)

        let show (books: Book list) =
            let previous = selectedId ()
            lv.BeginUpdate()
            lv.Items.Clear()
            for b in books do
                let status, date, rowColor, statusColor =
                    match b.Status with
                    | Available -> "Available", "", Color.White, green
                    | Borrowed d -> "Borrowed", d.ToString "yyyy-MM-dd  HH:mm", redSoft, red
                let item = new ListViewItem([| string b.Id; b.Title; b.Author; b.Genre; status; date |])
                item.Tag <- box b.Id
                item.BackColor <- rowColor
                item.UseItemStyleForSubItems <- false
                for i in 0 .. item.SubItems.Count - 1 do
                    item.SubItems.[i].ForeColor <- ink
                    item.SubItems.[i].Font <- fontBody
                item.SubItems.[4].ForeColor <- statusColor
                item.SubItems.[4].Font <- fontBold
                lv.Items.Add item |> ignore
                if previous = Some b.Id then item.Selected <- true
            lv.EndUpdate()

        lv.SelectedIndexChanged.Add(fun _ -> selChanged.Trigger())
        lv.SizeChanged.Add(fun _ -> fitColumns ())
        lv.KeyDown.Add(fun e -> if e.KeyCode = Keys.Delete then deletePressed.Trigger())
        fitColumns ()

        { Root = mkCard "All books" lv
          Show = show
          SelectedId = selectedId
          SelectionChanged = selChanged.Publish
          DeletePressed = deletePressed.Publish }


// ═══════════════════════════════════════════════
// MEMBER 7: Dashboard (stat cards + recent activity)
// ═══════════════════════════════════════════════
module DashboardPanel =
    open Theme

    type Parts =
        { Root: Control
          Update: Book list -> LogEntry list -> unit }

    let private statCard (caption: string) (color: Color) : Control * Label =
        let card = new Panel(Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding(0, 0, 12, 12))
        withBorder card |> ignore
        let value =
            new Label(Text = "0", Dock = DockStyle.Fill, Font = font 30.0f FontStyle.Bold,
                      ForeColor = color, TextAlign = ContentAlignment.MiddleLeft, Padding = Padding(20, 0, 0, 0))
        let cap =
            new Label(Text = caption, Dock = DockStyle.Top, Height = 38, Font = fontBody,
                      ForeColor = muted, Padding = Padding(20, 14, 0, 0))
        let bar = new Panel(Dock = DockStyle.Left, Width = 6, BackColor = color)
        card.Controls.Add value
        card.Controls.Add cap
        card.Controls.Add bar
        ((card :> Control), value)

    let create () : Parts =
        let (c1, v1) = statCard "Total books" accent
        let (c2, v2) = statCard "Available" green
        let (c3, v3) = statCard "Borrowed" red

        let lv =
            new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                         HeaderStyle = ColumnHeaderStyle.Nonclickable)
        lv.Columns.Add("Time", 170) |> ignore
        lv.Columns.Add("Action", 100) |> ignore
        lv.Columns.Add("Details", 600) |> ignore
        styleList lv
        lv.SizeChanged.Add(fun _ -> lv.Columns.[2].Width <- max 250 (lv.ClientSize.Width - 270))

        let recent = mkCard "Recent activity" lv

        let grid = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = bg)
        for _ in 1 .. 3 do
            grid.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 33.33f)) |> ignore
        grid.RowStyles.Add(RowStyle(SizeType.Absolute, 112.0f)) |> ignore
        grid.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
        grid.Controls.Add(c1, 0, 0)
        grid.Controls.Add(c2, 1, 0)
        grid.Controls.Add(c3, 2, 0)
        grid.Controls.Add(recent, 0, 1)
        grid.SetColumnSpan(recent, 3)

        let update (books: Book list) (log: LogEntry list) =
            let borrowed = books |> List.filter isBorrowed |> List.length
            v1.Text <- string books.Length
            v2.Text <- string (books.Length - borrowed)
            v3.Text <- string borrowed
            lv.BeginUpdate()
            lv.Items.Clear()
            for e in List.truncate 8 log do
                let item = new ListViewItem([| e.Time.ToString "yyyy-MM-dd HH:mm:ss"; e.Action; e.Details |])
                item.BackColor <- kindBack e.Kind
                item.UseItemStyleForSubItems <- false
                for i in 0 .. item.SubItems.Count - 1 do
                    item.SubItems.[i].ForeColor <- ink
                    item.SubItems.[i].Font <- fontBody
                lv.Items.Add item |> ignore
            lv.EndUpdate()

        { Root = grid :> Control; Update = update }


// ═══════════════════════════════════════════════
// MEMBER 7: Status bar (bottom)
// ═══════════════════════════════════════════════
module StatusBar =
    open Theme

    type Parts =
        { Root: Control
          Set: string -> Color -> unit }   // message + its color

    let create () : Parts =
        let lbl =
            new Label(Text = "●  Ready.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                      Padding = Padding(26, 0, 0, 0), ForeColor = muted, Font = fontSmall, BackColor = Color.White)

        let set (msg: string) (c: Color) =
            lbl.Text <- "●  " + msg
            lbl.ForeColor <- c

        { Root = lbl :> Control; Set = set }


// ═══════════════════════════════════════════════
// MEMBER 7: Activity Log page
// ═══════════════════════════════════════════════
module LogPanel =
    open Theme

    type Parts =
        { Root: Control
          Show: LogEntry list -> unit }

    let create () : Parts =
        let current = ref ([]: LogEntry list)

        let lv =
            new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true,
                         HideSelection = false, HeaderStyle = ColumnHeaderStyle.Nonclickable)
        lv.Columns.Add("Time", 170) |> ignore
        lv.Columns.Add("Action", 100) |> ignore
        lv.Columns.Add("Result", 100) |> ignore
        lv.Columns.Add("Details", 500) |> ignore
        styleList lv

        let fitColumns () =
            let rest = lv.ClientSize.Width - (170 + 100 + 100)
            lv.Columns.[3].Width <- max 250 rest
        lv.SizeChanged.Add(fun _ -> fitColumns ())

        let lblCount =
            new Label(Text = "0 actions", AutoSize = true, Font = fontBody, ForeColor = muted,
                      Margin = Padding(6, 10, 3, 3))
        let btnExport = mkBtn "Export CSV" 130 34 blue
        btnExport.Margin <- Padding(0, 4, 10, 4)

        let top = new FlowLayoutPanel(Dock = DockStyle.Fill, BackColor = bg)
        top.Controls.AddRange [| btnExport :> Control; lblCount |]

        let root = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = bg)
        root.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        root.RowStyles.Add(RowStyle(SizeType.Absolute, 48.0f)) |> ignore
        root.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
        root.Controls.Add(top, 0, 0)
        root.Controls.Add(mkCard "" lv, 0, 1)

        let show (log: LogEntry list) =
            current.Value <- log
            lv.BeginUpdate()
            lv.Items.Clear()
            for e in log do
                let item =
                    new ListViewItem([| e.Time.ToString "yyyy-MM-dd HH:mm:ss"; e.Action; kindText e.Kind; e.Details |])
                item.BackColor <- kindBack e.Kind
                item.UseItemStyleForSubItems <- false
                for i in 0 .. item.SubItems.Count - 1 do
                    item.SubItems.[i].ForeColor <- ink
                    item.SubItems.[i].Font <- fontBody
                let resultColor =
                    match e.Kind with
                    | Success -> green
                    | Failed -> red
                    | Info -> accent
                item.SubItems.[2].ForeColor <- resultColor
                item.SubItems.[2].Font <- fontBold
                lv.Items.Add item |> ignore
            lv.EndUpdate()
            lblCount.Text <- sprintf "%d actions (newest first)" log.Length

        btnExport.Click.Add(fun _ ->
            use dlg = new SaveFileDialog(Filter = "CSV file|*.csv", FileName = "library-log.csv")
            if dlg.ShowDialog() = DialogResult.OK then
                File.WriteAllText(dlg.FileName, toCsv current.Value, Encoding.UTF8))

        fitColumns ()
        { Root = root :> Control; Show = show }


// ═══════════════════════════════════════════════
// MEMBER 7: Main window (puts all the pieces together)
// ═══════════════════════════════════════════════
open Theme

let buildForm () =
    // The only mutable state in the whole app: the books and the log (newest first)
    let library = ref initialBooks
    let log = ref ([]: LogEntry list)

    let form =
        new Form(Text = "Library Management System",
                 Width = 1200, Height = 780,
                 MinimumSize = Size(1020, 680),
                 StartPosition = FormStartPosition.CenterScreen,
                 Font = fontBody,
                 BackColor = bg)

    // ---- the pieces, each built by a different member ----
    let side = Sidebar.create ()
    let dash = DashboardPanel.create ()
    let addP = AddBookPanel.create ()
    let searchP = SearchPanel.create ()
    let list = BookListView.create ()
    let borrowP = BorrowPanel.create ()
    let returnP = ReturnPanel.create ()
    let deleteP = DeletePanel.create ()
    let logP = LogPanel.create ()
    let status = StatusBar.create ()

    // ---- actions row (Books page) ----
    let flowActions = new FlowLayoutPanel(Dock = DockStyle.Fill, BackColor = bg)
    let lblHint =
        new Label(Text = "Select a book, then borrow, return or delete it (the Del key also works).",
                  AutoSize = true, Font = fontSmall, ForeColor = muted, Margin = Padding(8, 14, 3, 3))
    flowActions.Controls.AddRange [| borrowP.Root; returnP.Root; deleteP.Root; lblHint :> Control |]

    // ---- Books page ----
    let booksLayout = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = bg)
    booksLayout.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    booksLayout.RowStyles.Add(RowStyle(SizeType.Absolute, 120.0f)) |> ignore
    booksLayout.RowStyles.Add(RowStyle(SizeType.Absolute, 92.0f)) |> ignore
    booksLayout.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    booksLayout.RowStyles.Add(RowStyle(SizeType.Absolute, 56.0f)) |> ignore
    booksLayout.Controls.Add(addP.Root, 0, 0)
    booksLayout.Controls.Add(searchP.Root, 0, 1)
    booksLayout.Controls.Add(list.Root, 0, 2)
    booksLayout.Controls.Add(flowActions, 0, 3)

    // ---- the three pages ----
    let dashPage = mkPage "Dashboard" "A quick overview of your library." dash.Root
    let booksPage = mkPage "Books" "Add, search, borrow, return and delete books." booksLayout
    let logPage = mkPage "Activity Log" "Everything that happened in the system, newest first." logP.Root

    let pages = new Panel(Dock = DockStyle.Fill, BackColor = bg)
    pages.Controls.Add dashPage
    pages.Controls.Add booksPage
    pages.Controls.Add logPage

    let showPage (key: string) =
        dashPage.Visible <- (key = "Dashboard")
        booksPage.Visible <- (key = "Books")
        logPage.Visible <- (key = "Log")
        side.SetActive key

    // ---- content area = pages + status bar ----
    let content = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = bg)
    content.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    content.RowStyles.Add(RowStyle(SizeType.Percent, 100.0f)) |> ignore
    content.RowStyles.Add(RowStyle(SizeType.Absolute, 32.0f)) |> ignore
    content.Controls.Add(pages, 0, 0)
    content.Controls.Add(status.Root, 0, 1)

    form.Controls.Add content      // Fill first
    form.Controls.Add side.Root    // then the sidebar on the left

    // ---- helpers ----
    let selectedBook () =
        list.SelectedId() |> Option.bind (fun id -> library.Value |> List.tryFind (fun b -> b.Id = id))

    let updateButtons () =
        let sel = selectedBook ()
        borrowP.Update sel
        returnP.Update sel
        deleteP.Update sel

    let refresh () =
        let all = library.Value
        let shown = all |> searchByTitle (searchP.Query()) |> filterByStatus (searchP.Filter())
        list.Show shown
        dash.Update all log.Value
        side.SetBadge "Books" all.Length
        searchP.SetShown(sprintf "Showing %d of %d" shown.Length all.Length)
        updateButtons ()

    let record (action: string) (details: string) (kind: LogKind) =
        log.Value <- appendLog (makeEntry action details kind) log.Value
        logP.Show log.Value
        dash.Update library.Value log.Value
        side.SetBadge "Log" log.Value.Length

    let warn (msg: string) =
        MessageBox.Show(msg, "Library", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

    // Apply a Result: update state + log on Ok, show the error + log on Error
    let apply (action: string) (result: Result<Book list, string>) (okMsg: string) (onOk: unit -> unit) =
        match result with
        | Ok newList ->
            library.Value <- newList
            onOk ()
            refresh ()
            status.Set okMsg green
            record action okMsg Success
        | Error msg ->
            warn msg
            status.Set msg red
            record action msg Failed

    let doDelete () =
        match selectedBook () with
        | None -> warn "Please select a book first."
        | Some b ->
            let answer =
                MessageBox.Show(sprintf "Delete \"%s\" permanently?" b.Title, "Confirm delete",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            if answer = DialogResult.Yes then
                apply "Delete" (deleteBook b.Id library.Value) (sprintf "\"%s\" was deleted." b.Title) ignore
            else
                record "Delete" (sprintf "Deleting \"%s\" was cancelled." b.Title) Info

    // ---- wiring the events ----
    side.Navigated.Add(fun key -> showPage key)

    addP.Added.Add(fun (t, a, g) ->
        apply "Add" (addBook t a g library.Value)
              (sprintf "Book \"%s\" was added." (t.Trim()))
              (fun () ->
                  addP.Clear()
                  searchP.Reset()))

    searchP.Changed.Add(fun _ -> refresh ())
    list.SelectionChanged.Add(fun _ -> updateButtons ())
    list.DeletePressed.Add(fun _ -> doDelete ())
    deleteP.Clicked.Add(fun _ -> doDelete ())

    borrowP.Clicked.Add(fun _ ->
        match selectedBook () with
        | None -> warn "Please select a book first."
        | Some b ->
            let now = DateTime.Now
            apply "Borrow" (borrowBook b.Id now library.Value)
                  (sprintf "\"%s\" borrowed on %s." b.Title (now.ToString "yyyy-MM-dd HH:mm"))
                  ignore)

    returnP.Clicked.Add(fun _ ->
        match selectedBook () with
        | None -> warn "Please select a book first."
        | Some b ->
            apply "Return" (returnBook b.Id library.Value) (sprintf "\"%s\" was returned." b.Title) ignore)

    showPage "Dashboard"
    refresh ()
    record "Start" (sprintf "Application started with %d books." library.Value.Length) Info
    form