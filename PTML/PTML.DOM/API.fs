namespace PTML.DOM

open System
open System.IO
open MoonSharp.Interpreter
open PTML.DOM.Builder

module API =
    type ExecutionMethod =
    | SeqMethod
    | AsyncMethod

//#region PARSER
    let parseExecutionMethod (value: string) =
        match value with
        | "seq" -> SeqMethod
        | "async" -> AsyncMethod
        | _ -> failwith $"Invalid execute-method value: {value}"

//#region PTMLAPI CLASS
    type PTMLApi(document: PTMLDocument) =
        let mutable currentDocument = document

    //#region GET/SET BY ID
        let getValueById(id: string) =
            Manipulator.getTextById currentDocument id

        let setValueById(id: string)(value: string) =
            currentDocument <- Manipulator.setTextById currentDocument id value
    //#endregion
    
    //#region GET/SET BY NAME
        let getValueByName(name: string) =
            Manipulator.getTextByName currentDocument name

        let setValueByName(name: string)(value: string) =
            currentDocument <- Manipulator.setTextByName currentDocument name value
    //#endregion

    //#region FINDERS
        member _.FindById(id: string): ElementReference =
            let found = Manipulator.findById currentDocument id

            match found with
            | Some _ -> ElementReference((fun () -> getValueById id), (fun value -> setValueById id value))
            | None -> null

        member _.FindByName(name: string): ElementReference =
            let found = Manipulator.findByName currentDocument name

            match found with
            | Some _ -> ElementReference((fun () -> getValueByName name), (fun value -> setValueByName name value ))
            | None -> null
    //#endregion
        member this.GetElementById(id: string): ElementReference =
            this.FindById(id)

        member this.GetElementByName(name: string): ElementReference = 
            this.FindByName(name)

        member internal _.Document = currentDocument

    and [<AllowNullLiteral>] ElementReference(getValue: unit -> string, setValue: string -> unit) =
        member _.value
            with get () = getValue ()
            and set (value: string) = setValue value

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
                Path.GetDirectoryName(Path.GetFullPath(path))
            | None -> Environment.CurrentDirectory

        let fullPath =
            if Path.IsPathRooted(src) then
                Path.GetFullPath(src)
            else
                Path.Combine(baseDirectory, src) |> Path.GetFullPath

        if not (String.Equals(Path.GetExtension(fullPath), ".lua", StringComparison.OrdinalIgnoreCase)) then
            failwith $"The code source must use the .lua extension: {fullPath}"

        File.ReadAllText(fullPath)

    let private source(document: PTMLDocument)(documentPath: string option)(node: PTMLNode) =
        match Map.tryFind "src" node.Attributes with
        | Some src -> resolveSource documentPath src
        | None -> inlineSource document node

//#region REGISTERS
    let private registerTypes() =
        UserData.RegisterType<PTMLApi>() |> ignore
        UserData.RegisterType<ElementReference>() |> ignore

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