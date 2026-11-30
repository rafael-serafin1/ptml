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

    let private blank = Array.create defaultH (String.replicate wordSpaceW " ")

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
        | None -> translateCommonText text ori
        | Some _ -> failwith "Title shadow rendering is not implemented"
            