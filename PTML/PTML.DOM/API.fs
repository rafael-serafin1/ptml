namespace PTML.DOM
open System.Linq
open System.Collections.Generic

open PTML.DOM.Builder
open PTML.DOM.Match

module API =
    type ExecutionMethod =
    | SeqMethod
    | AsyncMethod

//#region PARSER
    let parseExecutionMethod (value: string) =
        match value with
        | "seq"     -> SeqMethod
        | "async"   -> AsyncMethod
        | _         -> failwith $"Invalid execute-method value: {value}"

//#region PTMLAPI CLASS
    type PTMLApi(document: PTMLDocument) =
        let mutable currentDocument: PTMLDocument = document

    //#region GET/SET
        //#region BY ID
        let getValueById(id: string) =
            Manipulator.getTextById currentDocument id

        let setValueById(id: string)(value: string) =
            currentDocument <- Manipulator.setTextById currentDocument id value
        //#endregion

        //#region BY NAME
        let getValueByName(name: string) =
            Manipulator.getTextByName currentDocument name

        let setValueByName(name: string)(value: string) =
            currentDocument <- Manipulator.setTextByName currentDocument name value
        //#endregion

        //#region BY NODE ID
        let getValueByNodeId(nodeId: NodeId) =
            Manipulator.getTextByNodeId currentDocument nodeId

        let setValueByNodeId(nodeId: NodeId)(value:string) =
            currentDocument <- Manipulator.setTextByNodeId currentDocument nodeId value

        //#endregion

        let setAttribute(attr: string)(value: string)(nodeId: NodeId) =
            currentDocument <- Manipulator.setAttributeByNodeId currentDocument nodeId attr value

        let getKind(kind: NodeKind) =
            match kind with
            | DocumentNode              -> "documentNode"
            | ElementNode (e: string)   -> e
            | TextNode _                -> "textNode"

        let ensureElementArray(array: ElementReference array): ElementReference array =
            if array.Count() = 0 then null 
                else array

        let tryFindIdByNodeId(nodeId: NodeId): string =
            Manipulator.tryFindIdByNodeId currentDocument nodeId

        let appendChildToParent (parent: ElementReference)(child: ElementReference) =
            currentDocument <- Manipulator.appendToParent currentDocument parent.NodeId child.NodeId

        let createElementReference (kind: NodeKind)(attributes: Map<string, string>): ElementReference =
            let node: PTMLNode      = Fabricator.fabricateNode kind attributes
            let nextId: int         = Fabricator.assumeNextId currentDocument
            let newNode: PTMLNode   = Fabricator.identify node nextId

            currentDocument <- Manipulator.appendToDocument currentDocument newNode.Id newNode

            ElementReference(newNode.Id, newNode.Kind, Some newNode.Attributes, getKind, (fun () -> getValueByNodeId newNode.Id), (fun value -> setValueByNodeId newNode.Id value), (fun id -> tryFindIdByNodeId newNode.Id))

    //#region FINDERS
        member private _.FindById(id: string): ElementReference =
            let found = Manipulator.findById currentDocument id

            match found with
            | None -> null
            | Some node -> ElementReference(node.Id, node.Kind, (Manipulator.getAttributesByNodeId currentDocument node.Id), getKind,(fun () -> getValueById id), (fun value -> setValueById id value), (fun id -> tryFindIdByNodeId id))

        member private _.FindByName(name: string): ElementReference =
            let found = Manipulator.findByName currentDocument name

            match found with
            | None -> null
            | Some node -> ElementReference(node.Id, node.Kind, (Manipulator.getAttributesByNodeId currentDocument node.Id), getKind,(fun () -> getValueByName name), (fun value -> setValueByName name value ), (fun id -> tryFindIdByNodeId id))

        member _.FindByNodeId(id: NodeId): ElementReference =
            let found = Manipulator.findByNodeId currentDocument id

            match found with
            | None -> null
            | Some node -> ElementReference(node.Id, node.Kind, (Manipulator.getAttributesByNodeId currentDocument node.Id), getKind, (fun () -> getValueByNodeId node.Id), (fun value -> setValueByNodeId node.Id value), (fun id -> tryFindIdByNodeId id))

        member _.FindAttributeFromElement(attr_name: string, element: ElementReference): string = 
            let found = Manipulator.findByNodeId currentDocument element.NodeId

            match found with
            | None -> null
            | Some node ->
                try
                    node.Attributes
                    |> Map.find attr_name
                with ex ->
                    "none"

    //#endregion
        member this.QueryElementById(id: string): ElementReference =
            this.FindById id

        member this.QueryElementByName(name: string): ElementReference = 
            this.FindByName name

        member this.GetParent(child: ElementReference): ElementReference =
            this.FindByNodeId (child.NodeId - 1)

        member this.GetChildren(parent: ElementReference): ElementReference array =
            let found = Manipulator.findByNodeId currentDocument parent.NodeId

            match found with
            | None -> null
            | Some node -> 
                node.Children
                |> List.map (fun id -> 
                    id 
                    |> this.FindByNodeId 
                ) 
                |> List.toArray
                |> ensureElementArray

        member _.SetAttributeValue(attr_name: string, attr_value: string, element: ElementReference) =
            setAttribute attr_name attr_value element.NodeId

        member _.AppendChild(parent: ElementReference)(child: ElementReference) =
            appendChildToParent parent child

        member _.CreateElementReference(tag_name: string)(attributes: Dictionary<string, string>) =
            let node = matchName tag_name

            let mapAttrs =
                if attributes = null || attributes.Count = 0 then
                    Map.empty
                else
                    attributes
                    |> Seq.map (fun kv -> kv.Key, kv.Value)
                    |> Map.ofSeq

            match node with
            | None -> null
            | Some n ->
                createElementReference n mapAttrs

        member _.GetDocument() = currentDocument                // expõe o documento atual para usar no Lua como parente para fazer append de childs
        member internal _.Document = currentDocument

    and [<AllowNullLiteral>] ElementReference(node_id: NodeId, kind: NodeKind, attributes: Map<string, string> option, getKind: NodeKind -> string, getValue: unit -> string, setValue: string -> unit, getId: NodeId -> string) =
        let convert(attrs: Map<string, string> option): Dictionary<string, string> =
            match attrs with
            | None -> Dictionary<string, string>()
            | Some map -> 
                let dict = Dictionary<string, string>()

                for KeyValue(k, v) in map do
                    dict.Add(k, v)
                    
                dict

        let mutable _kind = getKind kind

        member _.NodeId 
            with get () = node_id

        member _.Attributes 
            with get () =  attributes |> convert 

        member _.Value
            with get () = getValue ()
            and set (value: string) = setValue value

        member _.Kind
            with get () = _kind
            and private set (k: string) = _kind <- k

        member _.Id
            with get () = node_id |> getId

//#region CONVERSOR
    // <status type="todo">Converte um PTMLNode em ElementReference</status>
    let private conversor(node: PTMLNode): ElementReference option = 
        None