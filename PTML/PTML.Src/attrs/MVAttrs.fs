namespace PTML

open PTML.FontCode
open PTML.Escape

// Parsing of multi-value attributes
module MVAttrs =
    let parseMultiValued (multis: string): string option array =
        multis.Split(';')
            |> Array.map (fun value ->
                let trimmed = value.Trim()

                if trimmed = "" then None
                else Some trimmed
            )

    let parseMultiValuedOption (multis: string option): string array =
        match multis with
        | Some m ->
            m.Split ';'
            |> Array.map (fun value -> 
                let trimmed = value.Trim()
                trimmed
            )
        | None -> [|"none"|]
            
//#region FONT CODE
    let private multiFontCode (fonts: string option array): string option =
        fonts
        |> Array.choose fontCode
        |> String.concat ";"
        |> fun codes ->
            if codes = "" then 
                None
            else 
                Some codes

    let tryFontCode (attr: string option) =
        match attr with
        | None               -> None
        | Some (str: string) ->
            if str.Contains ';' then
                str
                |> parseMultiValued
                |> multiFontCode
            else
                fontCode attr
//#endregion

    let parseEscapes (sequences: string): EscapeSequence list =
        parseMultiValued sequences
        |> Array.map (function
            | Some sequence ->
                match tryMatchEscapeSequence sequence with
                | Some parsed -> parsed
                | None -> failwith $"Unexpected value in 'sequence': {sequence}."
            | None -> failwith "Escape sequence cannot be empty.")
        |> Array.toList