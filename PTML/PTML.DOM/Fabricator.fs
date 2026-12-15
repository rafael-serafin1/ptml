namespace PTML.DOM
open PTML.DOM.Builder

module Fabricator =
    let assumeNextId (document: PTMLDocument) =
        document.Nodes
            |> Map.toSeq
            |> Seq.map fst
            |> Seq.max
            |> (+) 1

    let fabricateNode (kind: NodeKind)(attributes: Map<string, string>): PTMLNode =
        {
            Id          = 0
            Kind        = kind
            Attributes  = attributes
            Children    = []
        }

    let identify (node: PTMLNode)(node_id: NodeId) =
        let newNode = { node with Id = node_id}
        newNode