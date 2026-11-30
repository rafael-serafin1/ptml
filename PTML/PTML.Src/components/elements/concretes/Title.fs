namespace PTML
open System

open PTML.Utils
open PTML.Global

module Title =
    type TitleShadow = 
    | Left
    | Right
    | Top
    | Bottom

    type TitleOutput = {
        output:         string array
        totalWidth:     int
        totalHeight:    int
    }

    let private defaultH = 5
    let private defaultW = 7
    let private wordSpaceW = 3

    let private blank = 
        Array.create defaultH (String.replicate wordSpaceW " ")

    let mutable private wordCount = 0

    let borderChars(border: Border) =
        match border with
        | Single        -> ("┌", "┐", "└", "┘", "─", "│")
        | Double        -> ("╔", "╗", "╚", "╝", "═", "║")
        | Classic       -> ("┍", "┑", "┕", "┙", "─", "│")
        | Bold          -> ("┏", "┓", "┗", "┛", "━", "┃")
        | Strange       -> ("╒", "╕", "╘", "╛", "═", "│")
        | Rounded       -> ("╭", "╮", "╰", "╯", "─", "│")
        | Border.Ascii  -> ("+", "+", "+", "+", "-", "|")
        | Borderless
        | NoBorder      -> ("", "", "", "", "", "")

    let private getBaseFont(): Map<char, string array> = 
        Map.ofList [
            'A', [| " █████ "; "██   ██"; "█████"; "██   ██"; "██   ██" |]
            'B', [| "████ "; "██   ██"; "██████ "; "█     █"; "██████ " |]
            'C', [| " ████"; "█    "; "█    "; "█    "; " ████" |]
            'D', [| "██████ "; "██   ██"; "██   ██"; "██   ██"; "██████ " |]
            'E', [| "███████"; "██     "; "█████  "; "██     "; "███████" |]
            'F', [| "█████"; "█    "; "████ "; "█    "; "█    " |]
            'G', [| " ████"; "█    "; "█ ███"; "█   █"; " ████" |]
            'H', [| "██   ██"; "██   ██"; "███████"; "██   ██"; "██   ██" |]
            'I', [| "███████"; "  █  "; "  █  "; "  █  "; "███████" |]
            'J', [| "███████"; "   █ "; "   █ "; "█  █ "; " ██  " |]
            'K', [| "█   █"; "█  █ "; "███  "; "█  █ "; "█   █" |]
            'L', [| "██     "; "██     "; "██     "; "██     "; "███████" |]
            'M', [| "█   █"; "██ ██"; "█ █ █"; "█   █"; "█   █" |]
            'N', [| "█   █"; "██  █"; "█ █ █"; "█  ██"; "█   █" |]
            'O', [| " █████ "; "██   ██"; "██   ██"; "██   ██"; " █████ " |]
            'P', [| "████ "; "█   █"; "████ "; "█    "; "█    " |]
            'Q', [| " ███ "; "█   █"; "█ █ █"; "█  ██"; " ████" |]
            'R', [| "██████ "; "██   ██"; "██████ "; "██  ██ "; "██   ██" |]
            'S', [| "███████"; "███    "; "███████"; "    ███"; "███████" |]
            'T', [| "█████"; "  █  "; "  █  "; "  █  "; "  █  " |]
            'U', [| "█   █"; "█   █"; "█   █"; "█   █"; " ███ " |]
            'V', [| "█   █"; "█   █"; "█   █"; " █ █ "; "  █  " |]
            'W', [| "██   ██"; "██   ██"; "██ █ ██"; "██ █ ██"; " ██ ██ " |]
            'X', [| "█   █"; " █ █ "; "  █  "; " █ █ "; "█   █" |]
            'Y', [| "█   █"; " █ █ "; "  █  "; "  █  "; "  █  " |]
            'Z', [| "█████"; "   █ "; "  █  "; " █   "; "█████" |]

            '0', [| "███████"; "██   ██"; "██   ██"; "██   ██"; "███████" |]
            '1', [| "  ███  "; " ████  "; "  ███  "; "  ███  "; "███████" |]
            '2', [| "███████"; "     ██"; "███████"; "██     "; "███████" |]
            '3', [| "████ "; "    █"; " ███ "; "    █"; "████ " |]
            '4', [| "█   █"; "█   █"; "█████"; "    █"; "    █" |]
            '5', [| "█████"; "█    "; "████ "; "    █"; "████ " |]
            '6', [| " ███ "; "█    "; "████ "; "█   █"; " ███ " |]
            '7', [| "█████"; "    █"; "   █ "; "  █  "; "  █  " |]
            '8', [| " ███ "; "█   █"; " ███ "; "█   █"; " ███ " |]
            '9', [| " ███ "; "█   █"; " ████"; "    █"; " ███ " |]

            ' ', blank

            '?', [| " ███ "; "█   █"; "   █ "; "     "; "  █  " |]
            '!', [| "  █  "; "  █  "; "  █  "; "     "; "  █  " |]
            '-', [| "     "; "     "; "█████"; "     "; "     " |]
            '.', [| "     "; "     "; "     "; "     "; "  █  " |]
        ]
        |> Map.map (fun character glyph ->
            if character = ' ' then glyph
            else glyph |> Array.map (fun row -> row.PadRight defaultW))

    let matchTitleType(str: string): Global.Orientation =
        match str.ToUpper() with
        | "HORIZONTAL" -> Orientation.Horizontal
        | "VERTICAL"   -> Orientation.Vertical
        | _            -> failwith $"Unknown type of title text: {str}"

    let matchShadowType (str: string option): TitleShadow option =
        match str with
        | None -> None
        | Some s ->
            match s.ToLower() with
            | "none"    -> None
            | "left"    -> Some Left
            | "right"   -> Some Right
            | "top"     -> Some Top
            | "bottom"  -> Some Bottom
            | _         -> failwith $"Unexpected shadow type: {str}"

//#region TITLE SHADOW
    let private drawTitleShadow
        (sourcePixels: Set<int * int>)
        (shadowPixels: Set<int * int>)
        (shadowStyle: Border)
        : Map<int * int, char> =
        let topLeft, topRight, bottomLeft, bottomRight, horizontal, vertical = borderChars shadowStyle

        let toChar (value: string) =
            if String.IsNullOrEmpty value then None else Some value.[0]

        let getShadowChar (x, y) =
            let north = Set.contains (x, y - 1) shadowPixels
            let east = Set.contains (x + 1, y) shadowPixels
            let south = Set.contains (x, y + 1) shadowPixels
            let west = Set.contains (x - 1, y) shadowPixels

            match north, east, south, west with
            | true, true, false, false -> bottomLeft
            | false, true, true, false -> topLeft
            | false, false, true, true -> topRight
            | true, false, false, true -> bottomRight
            | true, _, true, _ -> vertical
            | _, true, _, true -> horizontal
            | true, _, _, _
            | _, _, true, _ -> vertical
            | _ -> horizontal

        shadowPixels
        |> Set.toSeq
        |> Seq.choose (fun pixel ->
            if Set.contains pixel sourcePixels then
                None
            else
                getShadowChar pixel
                |> toChar
                |> Option.map (fun shadowChar -> pixel, shadowChar))
        |> Map.ofSeq

    let private translateShadowText(text: string)(ori: Orientation)(shadow: TitleShadow)(shadowStyle: Border): string =
        let font = getBaseFont()

        let glyphs =
            text.ToUpperInvariant().ToCharArray()
            |> Array.map (fun character ->
                Map.tryFind character font
                |> Option.defaultValue font.['?'])

        let rows =
            match ori with
            | Orientation.Horizontal ->
                Array.init defaultH (fun row ->
                    glyphs
                    |> Array.map (fun glyph -> glyph.[row])
                    |> String.concat " ")
            | Orientation.Vertical ->
                glyphs
                |> Array.collect (fun glyph -> Array.append glyph [| "" |])

        let sourcePixels =
            rows
            |> Array.mapi (fun y row ->
                row
                |> Seq.mapi (fun x character ->
                    if character = '█' then Some(x, y) else None)
                |> Seq.choose id)
            |> Array.collect Seq.toArray
            |> Set.ofArray

        let dx, dy =
            match shadow with
            | Left -> -1, 0
            | Right -> 1, 0
            | Top -> 0, -1
            | Bottom -> 0, 1

        let shadowPixels =
            sourcePixels
            |> Set.map (fun (x, y) -> x + dx, y + dy)

        let shadowMarks = drawTitleShadow sourcePixels shadowPixels shadowStyle

        if Map.isEmpty shadowMarks then
            String.concat "\n" rows
        else
            let minX = shadowMarks |> Map.toSeq |> Seq.map (fun ((x, _), _) -> x) |> Seq.min |> min 0
            let minY = shadowMarks |> Map.toSeq |> Seq.map (fun ((_, y), _) -> y) |> Seq.min |> min 0
            let shadowMaxX = shadowMarks |> Map.toSeq |> Seq.map (fun ((x, _), _) -> x) |> Seq.max
            let maxX = max ((rows |> Array.map String.length |> Array.max) - 1) shadowMaxX
            let maxY =
                max (rows.Length - 1) (shadowMarks |> Map.toSeq |> Seq.map (fun ((_, y), _) -> y) |> Seq.max)
                |> max 0
            let canvas = Array2D.create (maxY - minY + 1) (maxX - minX + 1) ' '
            let rowLengths = Array.zeroCreate<int> (maxY - minY + 1)

            rows
            |> Array.iteri (fun y row ->
                let canvasY = y - minY
                if row.Length > 0 then
                    rowLengths.[canvasY] <- row.Length + max 0 (-minX)
                    row
                    |> Seq.iteri (fun x character -> canvas.[canvasY, x - minX] <- character))

            shadowMarks
            |> Map.iter (fun (x, y) shadowChar ->
                let canvasX = x - minX
                let canvasY = y - minY
                canvas.[canvasY, canvasX] <- shadowChar
                rowLengths.[canvasY] <- max rowLengths.[canvasY] (canvasX + 1))

            Array.init (canvas.GetLength(0)) (fun y ->
                String(Array.init rowLengths.[y] (fun x -> canvas.[y, x])))
            |> String.concat "\n"
//#endregion

//#region TITLE PARSING
    let private translateCommonText(text: string)(ori: Orientation): string =
        let font = getBaseFont()
        
        let glyphs =
            text.ToUpperInvariant().ToCharArray()
            |> Array.map (fun character ->
                Map.tryFind character font
                |> Option.defaultValue font.['?'])

        let lines =
            match ori with
            | Orientation.Horizontal ->
                Array.init defaultH (fun row ->
                    glyphs
                    |> Array.map (fun glyph -> glyph.[row])
                    |> String.concat " ")
            | Orientation.Vertical ->
                glyphs
                |> Array.collect (fun glyph -> Array.append glyph [| "" |])

        String.concat "\n" lines

    let translateTextToTitle (text: string)(ori: Orientation)(shadow: TitleShadow option)(shadowStyle: Border): string =
        match shadow with
        | None   -> translateCommonText text ori
        | Some s ->
            translateShadowText text ori s shadowStyle
            