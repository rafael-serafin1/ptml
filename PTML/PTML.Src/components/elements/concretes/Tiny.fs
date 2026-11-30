namespace PTML
open System
open System.Linq

module Tiny =
    type Position =
    | Sup
    | Sub

    let private SUP: (char * char) array =
        [|
            (' ', ' ')
            ('a', 'ᵃ'); ('b', 'ᵇ'); ('c', 'ᶜ'); ('d', 'ᵈ'); ('e', 'ᵉ')
            ('f', 'ᶠ'); ('g', 'ᵍ'); ('h', 'ʰ'); ('i', 'ⁱ'); ('j', 'ʲ')
            ('k', 'ᵏ'); ('l', 'ˡ'); ('m', 'ᵐ'); ('n', 'ⁿ'); ('o', 'ᵒ')
            ('p', 'ᵖ'); ('r', 'ʳ'); ('s', 'ˢ'); ('t', 'ᵗ'); ('u', 'ᵘ')
            ('v', 'ᵛ'); ('w', 'ʷ'); ('x', 'ˣ'); ('y', 'ʸ'); ('z', 'ᶻ')
            ('A', 'ᴬ'); ('B', 'ᴮ'); ('D', 'ᴰ'); ('E', 'ᴱ'); ('G', 'ᴳ')
            ('H', 'ᴴ'); ('I', 'ᴵ'); ('J', 'ᴶ'); ('K', 'ᴷ'); ('L', 'ᴸ')
            ('M', 'ᴹ'); ('N', 'ᴺ'); ('O', 'ᴼ'); ('P', 'ᴾ'); ('R', 'ᴿ')
            ('T', 'ᵀ'); ('U', 'ᵁ'); ('V', 'ⱽ'); ('W', 'ᵂ')
            ('α', 'ᵅ'); ('β', 'ᵝ'); ('γ', 'ᵞ'); ('δ', 'ᵟ')
            ('ε', 'ᵋ'); ('θ', 'ᶿ'); ('φ', 'ᵠ'); ('χ', 'ᵡ')
            ('0', '⁰'); ('1', '¹'); ('2', '²'); ('3', '³'); ('4', '⁴')
            ('5', '⁵'); ('6', '⁶'); ('7', '⁷'); ('8', '⁸'); ('9', '⁹')
            ('+', '⁺'); ('-', '⁻'); ('=', '⁼'); ('(', '⁽'); (')', '⁾')
            ('/', '⁄')
        |]

    let private SUB: (char * char) array =
        [|
            (' ', ' ')
            ('a', 'ₐ'); ('e', 'ₑ'); ('h', 'ₕ'); ('i', 'ᵢ'); ('k', 'ₖ')
            ('l', 'ₗ'); ('m', 'ₘ'); ('n', 'ₙ'); ('o', 'ₒ'); ('p', 'ₚ')
            ('r', 'ᵣ'); ('s', 'ₛ'); ('t', 'ₜ'); ('u', 'ᵤ'); ('v', 'ᵥ')
            ('x', 'ₓ')
            ('β', 'ᵦ'); ('γ', 'ᵧ'); ('ρ', 'ᵨ'); ('φ', 'ᵩ'); ('χ', 'ᵪ')
            ('0', '₀'); ('1', '₁'); ('2', '₂'); ('3', '₃'); ('4', '₄')
            ('5', '₅'); ('6', '₆'); ('7', '₇'); ('8', '₈'); ('9', '₉')
            ('+', '₊'); ('-', '₋'); ('=', '₌'); ('(', '₍'); (')', '₎')
        |]

    let matchTinyPosition (str: string): Position =
        match str with
        | "super" -> Position.Sup
        | "sub"   -> Position.Sub
        | _ -> failwith $"Unknown value for position: {str}"

    let private matchPredicate (chr: char)(CHAR_ARRAY: (char * char) array) =
        CHAR_ARRAY
            .Where(fun (source, _) -> source = chr)
            .Select(fun (_, target) -> target)
            .FirstOrDefault()

    let private unmatchedPredicate (chr: char) =
        match chr with
        | '\u0000' -> '?'           // mesma coisa que '\0'
        | _        -> chr

    let private translateCharToSub (ch: char): char =
        matchPredicate ch SUB
        |> unmatchedPredicate

    let private translateCharToSup (ch: char): char =
        matchPredicate ch SUP
        |> unmatchedPredicate

    let private translateToSub (str: string) =
        str.ToLower().ToArray()
        |> Array.map (fun c -> translateCharToSub c)
        |> String.Concat

    let private translateToSup (str: string) =
        str.ToArray()
        |> Array.map (fun c -> translateCharToSup c)
        |> String.Concat 

    //#region ROOT_FUNCTION
    let translateTinyContent (pos: Position)(content: string) =
        match pos with
        | Sub -> translateToSub content
        | Sup -> translateToSup content
    //#endregion