namespace PTML.DOM
open System
open System.IO
open System.Linq

open MoonSharp.Interpreter

open PTML.DOM.Builder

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

    //#region FINDERS
        member _.FindById(id: string): ElementReference =
            let found = Manipulator.findById currentDocument id

            match found with
            | None -> null
            | Some node -> ElementReference(node.Id, node.Kind, getKind,(fun () -> getValueById id), (fun value -> setValueById id value), (fun id -> tryFindIdByNodeId id))

        member _.FindByName(name: string): ElementReference =
            let found = Manipulator.findByName currentDocument name

            match found with
            | None -> null
            | Some node -> ElementReference(node.Id, node.Kind, getKind,(fun () -> getValueByName name), (fun value -> setValueByName name value ), (fun id -> tryFindIdByNodeId id))

        member _.FindByNodeId(id: NodeId): ElementReference =
            let found = Manipulator.findByNodeId currentDocument id

            match found with
            | None -> null
            | Some node -> ElementReference(node.Id, node.Kind, getKind, (fun () -> getValueByNodeId node.Id), (fun value -> setValueByNodeId node.Id value), (fun id -> tryFindIdByNodeId id))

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

        member internal _.Document = currentDocument

    and [<AllowNullLiteral>] ElementReference(node_id: NodeId, kind: NodeKind, getKind: NodeKind -> string, getValue: unit -> string, setValue: string -> unit, getId: NodeId -> string) =
        let mutable _kind = getKind kind

        member _.NodeId 
            with get () = node_id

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

//#region NODES
    let private codeNodes(document: PTMLDocument) =
        let rec collect(node: PTMLNode) =
            let children =
                node.Children
                |> List.map (fun id ->
                    Map.tryFind id document.Nodes
                    |> Option.defaultWith (fun () -> failwith $"DOM node {id} does not exist."))

            let current =
                match node.Kind with
                | ElementNode "code" -> [ node ]
                | _ -> []

            current @ (children |> List.collect collect)

        Map.find document.Root document.Nodes |> collect

//#region DEFER
    let private parseDefer(attributes: Map<string, string>) =
        match Map.tryFind "defer" attributes with
        | None -> false
        | Some value ->
            match Boolean.TryParse(value) with
            | true, result -> result
            | false, _ -> failwith $"Invalid defer value: {value}"

//#region SOURCE
    let private inlineSource(document: PTMLDocument)(node: PTMLNode) =
        node.Children
        |> List.map (fun id ->
            Map.tryFind id document.Nodes
            |> Option.defaultWith (fun () -> failwith $"DOM node {id} does not exist.")
            |> fun child ->
                match child.Kind with
                | TextNode text -> text
                | _ -> failwith "Code elements can only contain text.")
        |> String.concat ""

    let private resolveSource(documentPath: string option)(src: string) =
        let baseDirectory =
            match documentPath with
            | Some path ->
                Path.GetDirectoryName(Path.GetFullPath path)
            | None -> Environment.CurrentDirectory

        let fullPath =
            if Path.IsPathRooted(src) then
                Path.GetFullPath(src)
            else
                Path.Combine(baseDirectory, src) |> Path.GetFullPath

        if not (String.Equals(Path.GetExtension fullPath, ".lua", StringComparison.OrdinalIgnoreCase)) then
            failwith $"The code source must use the .lua extension: {fullPath}"

        File.ReadAllText fullPath

    let private source(document: PTMLDocument)(documentPath: string option)(node: PTMLNode) =
        match Map.tryFind "src" node.Attributes with
        | Some (src: string) -> resolveSource documentPath src
        | None               -> inlineSource  document node

//#region REGISTERS
    let private registerTypes() =
        UserData.RegisterType<PTMLApi>()            |> ignore
        UserData.RegisterType<ElementReference>()   |> ignore

//#region EXECUTOR
    let execute (document: PTMLDocument) (documentPath: string option) (defer: bool) =
        let mutable currentDocument = document
        registerTypes()

        for node in codeNodes document do
            let shouldDefer = parseDefer node.Attributes

            if shouldDefer = defer then
                Map.tryFind "execute-method" node.Attributes
                |> Option.defaultValue "seq"
                |> parseExecutionMethod
                |> ignore

                let api = PTMLApi currentDocument
                let script = new Script(CoreModules.Preset_HardSandbox)
                script.Globals.Set("PTML", UserData.Create(api))
                script.DoString(source currentDocument documentPath node) |> ignore
                currentDocument <- api.Document

        currentDocument