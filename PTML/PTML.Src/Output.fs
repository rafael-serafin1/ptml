namespace PTML
open System
open System.Text
open System.Threading

open PTML.Buffer
open PTML.Spinner
open PTML.State
open PTML.FontCode
open PTML.OSC
open PTML.CSI
open PTML.MVAttrs

module Output =
    let private escape = "\x1b"
    let private resetCode = sprintf "%s[0m" escape
    
    let private cursorTo x y =
        sprintf "%s[%d;%dH" escape (y + 1) (x + 1)

//#region CURSOR_NONCOLOR_RELATED
    let private cursorRelated (shape: Cursor.Shape)(visible: string option)(blink: string option)
        : Cursor.Shape * bool * bool =
        let vis = 
            match visible with
            | Some v -> 
                match v with
                | "true" -> true
                | _      -> false    
            | None -> true 

        let blk = 
            match blink with
            | Some b ->
                match b with
                | "true" -> true
                | _      -> false
            | None -> false

        Tuple.Create(shape, vis, blk)    
 
    let private cursorInterpretNonColor (cursor_state: Cursor.Shape * bool * bool) =
        match cursor_state with
        | s, v, b ->
            parseCursor (Tuple.Create(s, b))
            showCursor v
//#endregion
    
    // escreve o char da célula, envolvendo-o em OSC 8 (hyperlink) quando cell.url = Some url
    let private appendCellChar (sb: StringBuilder) (cell: Cell) =
        match urlCode cell.url with
        | Some openCode ->
            sb.Append(openCode) |> ignore
            sb.Append(cell.char) |> ignore
            sb.Append(urlCloseCode) |> ignore
        | None ->
            sb.Append(cell.char) |> ignore

    // Junta tudo que o <cursor> estiliza numa única sequência a ser escrita
    let private ansiCursorStyle (cursor: Cursor) =
        cursorRelated cursor.sh cursor.v cursor.blk
        |> cursorInterpretNonColor

        [ cursorColorCode cursor.clr ]
        |> List.choose id
        |> String.concat ""

    let private styleCodes (cell: Cell) =
        [ 
            yield! Option.toList (foregroundCode cell.foreground)
            yield! Option.toList (backgroundCode cell.background)
            yield! Option.toList (tryFontCode cell.font)
        ]

    let private ansiStyle cell =
        match styleCodes cell with
        | [] -> None
        | codes -> Some(sprintf "%s[%sm" escape (String.concat ";" codes))

    let private shouldRenderCell (cell: Cell) =
        cell.char <> ' '
        || Option.isSome (foregroundCode cell.foreground)
        || Option.isSome (backgroundCode cell.background)
        || Option.isSome (tryFontCode cell.font)
        || Option.isSome (urlCode cell.url)

    let bufferToAnsi (buffer: Cell[,]) =
        let height = Array2D.length1 buffer
        let width = Array2D.length2 buffer
        let sb = StringBuilder()
        let mutable currentStyle = ""

        for y in 0 .. height - 1 do
            for x in 0 .. width - 1 do
                let cell = buffer.[y, x]
                if shouldRenderCell cell || Option.isSome cell.cursor then
                    match cell.spinner, cell.cursor with
                    | Some c, cc -> ()

                    | None, Some cc ->
                        let bytes = Encoding.UTF8.GetBytes(ansiCursorStyle cc)
                        System.Console.OpenStandardOutput().Write(bytes, 0, bytes.Length)

                    | None, None ->
                        sb.Append(cursorTo x y) |> ignore

                        match ansiStyle cell with
                        | Some style when style <> currentStyle ->
                            if currentStyle <> "" then
                                sb.Append(resetCode) |> ignore
                            sb.Append(style) |> ignore
                            currentStyle <- style
                        | None when currentStyle <> "" ->
                            sb.Append(resetCode) |> ignore
                            currentStyle <- ""
                        | _ -> ()
                        
                        appendCellChar sb cell

        if currentStyle <> "" then
            sb.Append(resetCode) |> ignore

        sb.ToString()

    // escreve um por um normalmente
    let printAnsiBuffer (buffer: Cell[,]) =
        Console.Write(bufferToAnsi buffer)

    // concatena tudo em uma string e escreve man
    let writeAnsiBuffer (buffer: Cell[,]) =
        let height = Array2D.length1 buffer

        let lines =
            Array.Parallel.init height (fun y ->
                let sb = StringBuilder()

                let width = Array2D.length2 buffer
                let mutable currentStyle = ""

                for x in 0 .. width - 1 do
                    let cell = buffer.[y, x]
                    match cell.spinner with
                    | Some _ -> ()
                    | None ->
                        match cell.cursor with
                        | Some cursor ->
                            sb.Append(cursorTo x y) |> ignore
                            sb.Append(ansiCursorStyle cursor) |> ignore

                        | None ->
                            if shouldRenderCell cell then
                                sb.Append(cursorTo x y) |> ignore

                                match ansiStyle cell with
                                | Some style when style <> currentStyle ->
                                    if currentStyle <> "" then
                                        sb.Append resetCode |> ignore

                                    sb.Append(style) |> ignore
                                    currentStyle <- style

                                | None when currentStyle <> "" ->
                                    sb.Append(resetCode) |> ignore
                                    currentStyle <- ""

                                | _ -> ()

                                appendCellChar sb cell

                if currentStyle <> "" then
                    sb.Append(resetCode) |> ignore

                sb.ToString()
            )
        Console.Out.Write(String.Concat(lines))

        let spinnerPositions = ResizeArray<int * int * Spinner>()
        for y in 0 .. Array2D.length1 buffer - 1 do
            for x in 0 .. Array2D.length2 buffer - 1 do
                match buffer.[y, x].spinner with
                | Some spinner ->
                    let frameWidth = max 1 (Spinner.firstFrame spinner.tp).Length
                    let mutable runStart = x

                    while runStart > 0 && buffer.[y, runStart - 1].spinner = Some spinner do
                        runStart <- runStart - 1

                    if (x - runStart) % frameWidth = 0 then
                        spinnerPositions.Add((x, y, spinner))
                        
                | None -> ()

        for x, y, spinner in spinnerPositions do
            Spinner.threadDraw(
                spinner.tp,
                x,
                y,
                spinner.interval,
                spinner.dur,
                spinner.complete
            )

    // usa threads para escrever cada linhas da matriz
    let writeAll(buffer: Cell[,]) = 
        let height = Array2D.length1 buffer

        let threads =
            [|
                for y in 0 .. height - 1 ->
                    Thread(ThreadStart(fun () ->
                        let sb = StringBuilder()

                        let width = Array2D.length2 buffer

                        for x in 0 .. width - 1 do
                            let cell = buffer.[y,x]

                            if shouldRenderCell cell then
                                sb.Append(cursorTo x y) |> ignore
                                appendCellChar sb cell

                        lock Console.Out ( fun () -> Console.Out.Write(sb.ToString()) )
                    ))
            |]

        threads |> Array.iter (fun t -> t.Start())
        threads |> Array.iter (fun t -> t.Join())

    let writeScrollingBuffer (lineWidth: int) (buffer: Cell[,]) =
        let width = Array2D.length2 buffer
        let height = Array2D.length1 buffer
        let lineWidth = max 1 lineWidth

        let mutable currentStyle = ""
        let mutable column = 0

        let lastVisibleColumns = Array.zeroCreate height
        let rowOffsets = Array.zeroCreate height
        
        let spinnerPositions = ResizeArray<int * int * Spinner>()
        let mutable outputLineCount = 0

        for y in 0 .. height - 1 do
            let mutable lastVisibleColumn = -1
            for x in 0 .. width - 1 do
                let cell = buffer.[y, x]
                if shouldRenderCell cell || Option.isSome cell.cursor then
                    lastVisibleColumn <- x

                match cell.spinner with
                | Some spinner ->
                    let frameWidth = max 1 (Spinner.firstFrame spinner.tp).Length
                    let mutable runStart = x
                    while runStart > 0 && buffer.[y, runStart - 1].spinner = Some spinner do
                        runStart <- runStart - 1
                    if (x - runStart) % frameWidth = 0 then
                        spinnerPositions.Add((x, y, spinner))
                | None -> ()

            lastVisibleColumns.[y] <- lastVisibleColumn
            rowOffsets.[y] <- outputLineCount
            outputLineCount <- outputLineCount + max 1 ((lastVisibleColumn + lineWidth) / lineWidth)

        for y in 0 .. height - 1 do
            for x in 0 .. lastVisibleColumns.[y] do
                if column = lineWidth then
                    Console.Out.Write("\r\n")
                    column <- 0

                let cell = buffer.[y, x]
                match cell.cursor with
                | Some cursor -> Console.Out.Write(ansiCursorStyle cursor)
                | None ->
                    match ansiStyle cell with
                    | Some style when style <> currentStyle ->
                        if currentStyle <> "" then
                            Console.Out.Write(resetCode)
                        Console.Out.Write(style)
                        currentStyle <- style
                    | None when currentStyle <> "" ->
                        Console.Out.Write(resetCode)
                        currentStyle <- ""
                    | _ -> ()
                    match urlCode cell.url with
                    | Some openCode ->
                        Console.Out.Write(openCode)
                        Console.Out.Write(cell.char)
                        Console.Out.Write(urlCloseCode)
                    | None -> Console.Out.Write(cell.char)
                column <- column + 1

            if currentStyle <> "" then
                Console.Out.Write(resetCode)
                currentStyle <- ""
            Console.Out.Write("\r\n")
            column <- 0

        let struct (_, finalCursorY) = Console.GetCursorPosition()
        let windowHeight = Console.WindowHeight
        for x, y, spinner in spinnerPositions do
            let screenX = x % lineWidth
            let screenY = finalCursorY - outputLineCount + rowOffsets.[y] + x / lineWidth
            if screenX < lineWidth && screenY >= 0 && screenY < windowHeight then
                Spinner.threadDraw(
                    spinner.tp,
                    screenX,
                    screenY,
                    spinner.interval,
                    spinner.dur,
                    spinner.complete
                )

    // O que a Output acredita estar na tela agora (último frame desenhado).
    let mutable private terminalState: State.BufferState option = None

    // Tamanho físico atual do terminal. Terminais sem TTY (pipe, CI, etc.)
    // lançam exceção ao ler WindowWidth/WindowHeight; nesse caso caímos
    // pro próprio tamanho do buffer que está sendo desenhado.
    let private physicalDimensions (fallbackWidth: int) (fallbackHeight: int) =
        try
            Console.WindowWidth, Console.WindowHeight
        with _ ->
            fallbackWidth, fallbackHeight

    let private ensureState width height =
        match terminalState with
        | Some s -> s
        | None ->
            let s = State.createState width height
            terminalState <- Some s
            s
            
    let getState () = terminalState
    let invalidateState () = terminalState <- None
    let private fullRedraw (buffer: Cell[,]) =
        writeAnsiBuffer buffer

    // Trava de segurança: se o usuário estiver arrastando a borda da janela
    // continuamente, não queremos entrar num loop de redraw infinito.
    let private maxRedrawAttempts = 3
    let render (buffer: Cell[,]) =
        let bufferHeight = Array2D.length1 buffer
        let bufferWidth = Array2D.length2 buffer

        let rec attempt (n: int) =
            let state = ensureState bufferWidth bufferHeight
            let (widthBefore, heightBefore) = physicalDimensions bufferWidth bufferHeight
            let needsFullRedraw =
                state.firstRender || State.hasResized state widthBefore heightBefore

            if needsFullRedraw then
                fullRedraw buffer
            else
                writeAnsiBuffer buffer

            let (widthAfter, heightAfter) = physicalDimensions bufferWidth bufferHeight
            let changedDuringWrite =
                widthAfter <> widthBefore || heightAfter <> heightBefore

            if changedDuringWrite && n < maxRedrawAttempts then
                // o terminal mudou de tamanho embaixo da gente: descarta o
                // estado conhecido e tenta desenhar de novo já ciente disso
                terminalState <- Some(State.invalidate state widthAfter heightAfter)
                attempt (n + 1)
            else
                let (finalWidth, finalHeight) = physicalDimensions bufferWidth bufferHeight
                let synced, _ = State.sync state buffer finalWidth finalHeight
                terminalState <- Some synced

        attempt 1