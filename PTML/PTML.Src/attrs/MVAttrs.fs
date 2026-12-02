namespace PTML

open PTML.FontCode

// Parsing of multi-value attributes
module MVAttrs =
    let parseMultiValued (multis: string): string option array =
        multis.Split(';')
            |> Array.map (fun value ->
                let trimmed = value.Trim()

                if trimmed = "" then None
                else Some trimmed
            )
            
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