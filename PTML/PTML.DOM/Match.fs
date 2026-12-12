namespace PTML.DOM
open PTML.DOM.Builder

module Match =
//#region PRIVATES
    let private validTags =
        Set.ofList
            [
                "frag"
                "text"
                "row"
                "column"
                "layer"
                "box"
                "block"
                "terminal"
                "cell"
                "snippet"
                "spinner"
                "hr"
                "progress"
                "escape"
                "frame"
                "cursor"
                "tree"
                "list"
                "code"
                "char"
                "tiny"
                "title"
                "notification"
            ]

    let private nodeKind(name: string) =
        NodeKind.ElementNode name

//#region PUBLICS
    let matchName(name: string) = 
        if validTags.Contains name then
            Some (nodeKind name)
        else
            None