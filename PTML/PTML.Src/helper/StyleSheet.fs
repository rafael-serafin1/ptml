namespace PTML
open System
open System.Net

open PTML.FontCode
open PTML.MVAttrs
open PTML.OSC

module StyleSheet =
    let private esc = "\x1b"

//#region MARKDOWN STYLE
    let private markdownColorStyle(fg: string option)(bg: string option): string =
        [
            fg
            |> Option.filter (fun color -> color <> "none")
            |> Option.map (fun color -> sprintf "color: %s" (matchColorAliasTerminal (Some color)))
            bg
            |> Option.filter (fun color -> color <> "none")
            |> Option.map (fun color -> sprintf "background-color: %s" (matchColorAliasTerminal (Some color)))
        ]
        |> List.choose id
        |> String.concat "; "


    let private markdownFontStyle(text: string)(font: string option): string =
        let styles = ResizeArray<string>()
        let decorations = ResizeArray<string>()

        for value in parseMultiValuedOption font do
            match value with
            | "bold" -> styles.Add("font-weight: bold")
            | "dim" -> styles.Add("opacity: 0.5")
            | "italic" -> styles.Add("font-style: italic")
            | "underline" -> decorations.Add("underline")
            | "slow-blink"
            | "rapid-blink"
            | "none" -> ()
            | "reverse" -> styles.Add("filter: invert(1)")
            | "conceal" -> styles.Add("visibility: hidden")
            | "strike-through" -> decorations.Add("line-through")
            | "overline" -> decorations.Add("overline")
            | "double-underline" -> decorations.Add("underline double")
            | _ -> ()

        let encodedText = WebUtility.HtmlEncode text

        let decoratedText =
            decorations
            |> Seq.fold (fun current decoration ->
                sprintf "<span style=\"text-decoration: %s\">%s</span>" decoration current
            ) encodedText

        match styles.Count with
        | 0 -> decoratedText
        | _ -> sprintf "<span style=\"%s\">%s</span>" (String.concat "; " styles) decoratedText


    let private markdownStyle (text:string)(fg: string option)(bg: string option)(font: string option)(url: string option): string =
        let styledText = markdownFontStyle text font
        let colorStyle = markdownColorStyle fg bg

        let styledText =
            if String.IsNullOrEmpty colorStyle then
                styledText
            else
                sprintf "<span style=\"%s\">%s</span>" colorStyle styledText

        match url with
        | Some link -> sprintf "<a href=\"%s\">%s</a>" (WebUtility.HtmlEncode link) styledText
        | None -> styledText

//#region TERMINAL STYLE
    let private terminalStyle(text: string) (fg: string option) (bg: string option) (font: string option) (url: string option): string =
        let styleCodes =
            [
                foregroundCode fg
                backgroundCode bg
                tryFontCode font
            ]
            |> List.choose id

        let style =
            match styleCodes with
            | [] -> ""
            | codes -> sprintf "%s[%sm" esc (String.concat ";" codes)

        let reset =
            if List.isEmpty styleCodes then ""
            else sprintf "%s[0m" esc

        let urlStart = urlCode url |> Option.defaultValue ""
        let urlEnd = if Option.isSome url then urlCloseCode else ""

        urlStart + style + text + reset + urlEnd

//#region CALLER
    let stylishText (text: string) (fg: string option) (bg: string option) (font: string option) (url: string option) (scope: string): string =
        match scope with
        | "terminal" -> terminalStyle text fg bg font url
        | "markdown" -> markdownStyle text fg bg font url
        | _          -> failwith $"Unexpected scope: '{scope}'"
