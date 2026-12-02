namespace PTML

module Escape =
    let private tabSize = 4
    type EscapeSequence =
    | NewLine
    | Break
    | HorizontalTab
    | VerticalTab
    | BackSpace
    | AudibleBell
    | FormFeed
    | CarriageReturn

    let tryMatchEscapeSequence =
        function
        | "new-line"
        | "break"           -> Some EscapeSequence.Break
        | "horizontal-tab"  -> Some HorizontalTab
        | "vertical-tab"    -> Some VerticalTab
        | "audible-bell"    -> Some AudibleBell
        | "backspace"       -> Some BackSpace
        | "form-feed"       -> Some FormFeed
        | "carriage-return" -> Some CarriageReturn
        | _                 -> None

    let chars(seq: EscapeSequence): string =
        match seq with
        | NewLine | Break   -> "\n"
        | HorizontalTab     -> "\t"
        | VerticalTab       -> "\v"
        | BackSpace         -> "\b"
        | AudibleBell       -> "\a"
        | FormFeed          -> "\f"
        | CarriageReturn    -> "\r"

    let concatEscapes(sequences: EscapeSequence list, multi: int): string =
        let sequenceText = sequences |> List.map chars |> String.concat ""
        String.replicate multi sequenceText


    let resolveEscapeMetrics(sequences: EscapeSequence list, multiplier: int) =
        sequences
        |> List.map (fun sequence ->
            match sequence with
            | EscapeSequence.NewLine
            | EscapeSequence.Break
            | EscapeSequence.VerticalTab
            | EscapeSequence.FormFeed       -> (0, max 1 multiplier)
            | EscapeSequence.HorizontalTab  -> (tabSize * multiplier, 0)
            | EscapeSequence.CarriageReturn
            | EscapeSequence.BackSpace
            | EscapeSequence.AudibleBell    -> (0, 0))
        |> List.fold (fun (totalWidth, totalHeight) (width, height) ->
            totalWidth + width, totalHeight + height) (0, 0)

    let calculateTextMetrics(text: string): (int * int) =
        let mutable maxWidth = 0
        let mutable currentWidth = 0
        let mutable lines = 1

        let updateLine () =
            if currentWidth > maxWidth then
                maxWidth <- currentWidth

            currentWidth <- 0

        for ch in text do
            match ch with
            | '\n'
            | '\v'
            | '\f' ->
                updateLine ()
                lines <- lines + 1

            | '\r' -> currentWidth <- 0

            | '\t' ->
                let spaces = tabSize - (currentWidth % tabSize)
                currentWidth <- currentWidth + spaces

            | '\b' -> currentWidth <- max 0 (currentWidth - 1)

            | _    -> currentWidth <- currentWidth + 1
        updateLine ()
        (maxWidth, lines)