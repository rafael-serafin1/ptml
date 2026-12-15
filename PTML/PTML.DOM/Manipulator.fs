namespace PTML.DOM

open PTML.DOM.Builder
open PTML.DOM.Fabricator
module Manipulator =
//#region FINDERS
    let findById (document: PTMLDocument) (id: string) =
        document.Nodes
        |> Map.tryPick (fun _ node ->
            match Map.tryFind "id" node.Attributes with
            | Some nodeId when nodeId = id -> Some node
            | _ -> None)

    let findByName (document: PTMLDocument) (name: string) =
        let rec search (nodeId: NodeId) =
            match Map.tryFind nodeId document.Nodes with
            | None                  -> None
            | Some (node: PTMLNode) ->
                match node.Kind with
                | ElementNode tagName when tagName = name ->
                    Some node
                | _ ->
                    node.Children
                    |> List.tryPick search

        search document.Root

    let findByNodeId (document: PTMLDocument) (id: NodeId) =
        document.Nodes
        |> Map.tryFind id
        
    //#region TEXT_GETTERS
    let getText (document: PTMLDocument) (node: PTMLNode) =
        let rec getNodeText node =
            match node.Kind with
            | TextNode text -> text
            | ElementNode _
            | DocumentNode ->
                node.Children
                |> List.map (fun id ->
                    Map.tryFind id document.Nodes
                    |> Option.defaultWith (fun () -> failwith $"DOM node {id} does not exist."))
                |> List.map getNodeText
                |> String.concat ""

        getNodeText node

    let getId (document: PTMLDocument)(node: PTMLNode) =
        match node.Kind with
        | TextNode    _ -> null
        | DocumentNode  -> null
        | ElementNode _ -> 
            node.Attributes
            |> Map.tryFind "id"
            |> Option.defaultValue ""

    let getAttributes(node: PTMLNode) =
        if node.Attributes.Count = 0 then
            None
        else
            Some node.Attributes

    let getAttributesByNodeId(document: PTMLDocument)(nodeId: NodeId) =
            let found = findByNodeId document nodeId

            match found with
            | None -> None
            | Some node -> 
                match getAttributes node with
                | None -> None
                | Some attrs -> Some attrs

    let getTextById (document: PTMLDocument) (id: string) =
        findById document id
        |> Option.map (getText document)
        |> Option.defaultValue ""

    let getTextByName (document: PTMLDocument)(name: string) =
        findByName document name
        |> Option.map (getText document)
        |> Option.defaultValue ""

    let getTextByNodeId (document: PTMLDocument)(nodeId: NodeId) =
        findByNodeId document nodeId
        |> Option.map (getText document)
        |> Option.defaultValue ""


    let getAttributesById (document: PTMLDocument)(id: string) =
        let found = 
            findById document id
            |> Option.map getAttributes

        match found with
        | None -> None
        | Some map -> map
        

//#region MISCELANEOUS
    let tryFindIdByNodeId (document: PTMLDocument)(nodeId: NodeId) =
        nodeId
        |> findByNodeId document
        |> Option.map (getId document)
        |> Option.defaultValue ""

//#region TEXT_SETTERS
    let setTextById (document: PTMLDocument) (id: string) (value: string) =
        match findById document id with
        | None -> document
        | Some node ->
            let nextId = assumeNextId document

            let textNode = {
                Id = nextId
                Kind = TextNode value
                Attributes = Map.empty
                Children = []
            }

            let updatedNode = { node with Children = [ nextId ] }

            {
                document with
                    Nodes =
                        document.Nodes
                        |> Map.add nextId textNode
                        |> Map.add node.Id updatedNode
            }

    let setTextByName (document: PTMLDocument) (name: string) (value: string) =
        match findByName document name with
        | None -> document
        | Some node ->
            let nextId =
                document.Nodes
                |> Map.toSeq
                |> Seq.map fst
                |> Seq.max
                |> (+) 1

            let textNode = {
                Id = nextId
                Kind = TextNode value
                Attributes = Map.empty
                Children = []
            }

            let updatedNode = { node with Children = [ nextId ] }

            {
                document with
                    Nodes =
                        document.Nodes
                        |> Map.add nextId textNode
                        |> Map.add node.Id updatedNode
            }

    let setTextByNodeId (document: PTMLDocument) (nodeId: NodeId) (value: string) =
        match findByNodeId document nodeId with
        | None -> document
        | Some node ->
            let nextId =
                document.Nodes
                |> Map.toSeq
                |> Seq.map fst
                |> Seq.max
                |> (+) 1

            let textNode = {
                Id = nextId
                Kind = TextNode value
                Attributes = Map.empty
                Children = []
            }

            let updatedNode = { node with Children = [ nextId ] }

            {
                document with
                    Nodes =
                        document.Nodes
                        |> Map.add nextId textNode
                        |> Map.add node.Id updatedNode
            }

    let setAttributeByNodeId (document: PTMLDocument)(nodeId: NodeId)(attr: string)(value: string) =
        match findByNodeId document nodeId with
        | None -> document
        | Some node ->
            let appendAttribute = node.Attributes.Add(attr, value)
            let updateNode = { node with Attributes = appendAttribute }

            {
                document with 
                    Nodes = 
                        document.Nodes
                        |> Map.add node.Id updateNode
            }

//#region LIST RELATED

    let appendToParent(document: PTMLDocument)(parent: NodeId)(child: NodeId) =
        match findByNodeId document parent with
        | None -> document
        | Some pNode ->
        
        match findByNodeId document child with
        | None -> document
        | Some cNode ->
        
        let removeChild (node: PTMLNode) =
            let children =
                node.Children
                |> List.filter (fun id -> id <> cNode.Id)

            { node with Children = children }

        let updateNode =
            let children =
                pNode.Children
                |> List.filter (fun id -> id <> cNode.Id)

            { pNode with Children = children @ [ cNode.Id ] }

        {
            document with
                Nodes =
                    document.Nodes
                    |> Map.map (fun _ node -> removeChild node)
                    |> Map.add pNode.Id updateNode
        }
        

    let appendToDocument (document: PTMLDocument)(node_id: NodeId)(node: PTMLNode) =
        let newNodes = document.Nodes.Add(node_id, node)

        let newDocs: PTMLDocument =  { document with Nodes = newNodes}

        newDocs