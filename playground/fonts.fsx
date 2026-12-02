open System

let  escape = "\x1b"

let fontCode = function
        | Some "bold"             -> Some "1"
        | Some "dim"              -> Some "2"
        | Some "italic"           -> Some "3"
        | Some "underline"        -> Some "4"
        | Some "slow-blink"       -> Some "5"
        | Some "rapid-blink"      -> Some "6"
        | Some "reverse"          -> Some "7"
        | Some "conceal"          -> Some "8"
        | Some "strike-through"   -> Some "9"
        | Some "overline"         -> Some "53"
        | Some "double-underline" -> Some "21"
        | _                       -> None

// recebe algo como "italic;bold" e tem que retornar [|"italic";"bold"|]
let parseMultiValued (multis: string): string option array =
    multis.Split(';')
        |> Array.map (fun value ->
            let trimmed = value.Trim()
            if trimmed = "" then None
            else Some trimmed
        )

let multiFontCode (fonts: string option array) =
    fonts
    |> Array.choose fontCode
    |> String.concat ";"
    |> fun codes ->
        if codes = "" then ""
        else sprintf "[%sm" codes

let collectedFonts = parseMultiValued "italic;bold;underline"
let multiFonts = multiFontCode collectedFonts

printfn "%sEAE%s[0m" multiFonts 
