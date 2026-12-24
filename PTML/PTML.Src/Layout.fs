namespace PTML

open System

open PTML.Tree
open PTML.Token
open PTML.Spinner
open PTML.Escape
open PTML.Overflow
open PTML.Char
open PTML.Global
open PTML.Tiny
open PTML.Title
open PTML.Notification

module Layout =
    type Metrics =
        {
            x: int
            y: int

            w: int
            h: int
        }

    type PositionedWidget =
        | PositionedCharWidget of codename: CharCodename * metrics: Metrics
        | PositionedCursorWidget of
            shape: Cursor.Shape *
            blink: string option *
            color: string option *
            visible: string option *
            metrics: Metrics
        | PositionedHrWidget of 
            ori: Orientation *
            oftype: string * 
            width: Dimension * 
            height: Dimension * 
            metrics: Metrics
        | PositionedSpinnerWidget of
            text: Types *
            interval: string *
            duration: string *
            completed: string *
            foreground: string option *
            background: string option *
            metrics: Metrics
        | PositionedTextWidget of
            text: string *
            foreground: string option *
            background: string option *
            font: string option *
            url: string option *
            metrics: Metrics
        | PositionedFragWidget of
            text: string *
            foreground: string option *
            background: string option *
            font: string option *
            url: string option *
            metrics: Metrics
        | PositionedTitleWidget of
            text: string *
            orientation: Orientation *
            shadow: TitleShadow option *
            shadowStyle: Border option *
            foreground: string option *
            background: string option *
            font: string option *
            metrics: Metrics
        | PositionedTinyWidget of
            text: string *
            position: Position *
            foreground: string option *
            background: string option *
            font: string option *
            url: string option *
            metrics: Metrics
        | PositionedRowWidget of
            width: Dimension *
            overflow: OverflowValues *
            border: Border *
            gap: int *
            align: Align option *
            metrics: Metrics *
            children: PositionedWidget list
        | PositionedColumnWidget of
            width: Dimension *
            overflow: OverflowValues *
            border: Border *
            gap: int *
            yAlign: Align option *
            metrics: Metrics *
            children: PositionedWidget list
        | PositionedDepthWidget of
            index: int *
            overflow: OverflowValues *
            zAlign: Align option *
            gap: int *
            metrics: Metrics *
            children: PositionedWidget list
        | PositionedCellWidget of metrics: Metrics * children: PositionedWidget list
        | PositionedBoxWidget of
            width: Dimension *
            height: Dimension *
            overflow: OverflowValues *
            border: Border *
            borderColor: string option *
            align: Align option *
            padding: int *
            int *
            metrics: Metrics *
            children: PositionedWidget list
        | PositionedBlockWidget of
            width: Dimension *
            height: Dimension *
            overflow: OverflowValues *
            border: Border *
            borderColor: string option *
            name: string option *
            align: Align option *
            padding: int *
            int *
            metrics: Metrics *
            children: PositionedWidget list
        | PositionedGridWidget of
            border: Border *
            borderColor: string option *
            metrics: Metrics *
            children: GridLayout list
        | PositionedTerminalWidget of
            width: Dimension *
            height: Dimension *
            foreground: string option *
            background: string option *
            xAlign: Align option *
            yAlign: Align option *
            windowT: string *
            tabT: string *
            metrics: Metrics *
            children: PositionedWidget list
        | PositionedProgressWidget of
            tp: Progress.ProgressType *
            value: int *
            max: int *
            width: Dimension *
            height: Dimension *
            show: string option *
            metrics: Metrics
        | PositionedEscapeWidget of 
            escseq: string 
            * sequence: EscapeSequence list 
            * multiplier: int 
            * metrics: Metrics

        | PositionedFrameWidget of
            frame: Frames.FrameWorks *
            fc: string option *
            width: Dimension *
            height: Dimension *
            overflow: OverflowValues *
            align: Align option *
            padding: int *
            int *
            metrics: Metrics *
            children: PositionedWidget list
        
        | PositionedNotificationWidget of
            text      : string
            * from    : string
            * title   : string
            * focus   : bool
            * urgency : NotificationUrgency
            * sound   : NotificationSound
            * metrics : Metrics

    /// GRID TYPES
    and GridCell =
        {
            col: int
            row: int
            metrics: Metrics
            widget: PositionedWidget
        }

    and GridSeparator =
        | HorizontalSeparator of y: int
        | VerticalSeparator of x: int

    and GridLayout =
        {
            cols: int
            rows: int
            cells: GridCell list
            separators: GridSeparator list
        }

    //HELPER
    let rec containsCell widgets =
        widgets
        |> List.exists (function
            | CellWidget _ -> true
            | RowWidget(_, _, _, _, _, children)
            | ColumnWidget(_, _, _, _, _, children)
            | DepthWidget(_, _, _, _, children)
            | BoxWidget(_, _, _, _, _, _, _, _, children)
            | BlockWidget(_, _, _, _, _, _, _, _, _, children)
            | TerminalWidget(_, _, _, _, _, _, _, _, children) -> containsCell children
            | _ -> false)

    let private matchBorderOption (str: string option) : Border option =
        match str with
        | None -> Some Single
        | Some s ->
            match s.ToLower() with
            | "single" -> Some Single
            | "double" -> Some Double
            | "classic" -> Some Classic
            | "bold" -> Some Bold
            | "strange" -> Some Strange
            | "rounded" -> Some Rounded
            | "ascii" -> Some Border.Ascii
            | _ -> failwith $"Unexpected type of border: {s}"

    let private charWidth = 1
    let private lineHeight = 1

    (* DIMENSION RESOLVE HELPER *)
    let resolveDimension dimension parentSize fallback =
        match dimension with
        | Auto -> fallback
        | Fixed value -> value
        | Percent p ->
            match parentSize with
            | Some parent -> max 0 (parent * p / 100)
            | None -> fallback

    let resolveDimensionHr (dimension, parentSize: int option) : int =
        match dimension with
        | Auto ->
            match parentSize with
            | Some p -> p
            | None -> 0
        | Fixed value -> value
        | Percent p ->
            match parentSize with
            | Some parent -> max 0 (parent * p / 100)
            | None -> 0

    (* SHIFTING WIDGETS METRICS *)
    let rec private shiftWidget dx dy widget =
        let shiftMetrics metrics =
            { metrics with
                x = metrics.x + dx
                y = metrics.y + dy
            }

        match widget with
        | PositionedCharWidget(codename, metrics) -> PositionedCharWidget(codename, shiftMetrics metrics)
        | PositionedCursorWidget(sh, blk, clr, v, m) -> PositionedCursorWidget(sh, blk, clr, v, shiftMetrics m)
        | PositionedHrWidget(ori, oftype, width, height, metrics) ->
            PositionedHrWidget(ori, oftype, width, height, shiftMetrics metrics)
        | PositionedSpinnerWidget(tp, interval, duration, completed, fg, bg, metrics) ->
            PositionedSpinnerWidget(tp, interval, duration, completed, fg, bg, shiftMetrics metrics)
        | PositionedTextWidget(text, fg, bg, font, url, metrics) ->
            PositionedTextWidget(text, fg, bg, font, url, shiftMetrics metrics)
        | PositionedFragWidget(text, fg, bg, font, url, metrics) ->
            PositionedTextWidget(text, fg, bg, font, url, shiftMetrics metrics)
        | PositionedTitleWidget(text, ori, sh, ss, fg, bg, f, m) ->
            PositionedTitleWidget(text, ori, sh, ss, fg, bg, f, shiftMetrics m)
        | PositionedTinyWidget(text, pos, fg, bg, font, url, metrics) ->
            PositionedTinyWidget(text, pos, fg, bg, font, url, shiftMetrics metrics)
        | PositionedRowWidget(width, overflow, border, gap, align, metrics, children) ->
            PositionedRowWidget(width, overflow, border, gap, align, shiftMetrics metrics, children)
        | PositionedColumnWidget(width, overflow, border, gap, yAlign, metrics, children) ->
            PositionedColumnWidget(width, overflow, border, gap, yAlign, shiftMetrics metrics, children)
        | PositionedCellWidget(metrics, children) -> PositionedCellWidget(shiftMetrics metrics, children)
        | PositionedGridWidget(border, borderColor, metrics, children) ->
            let shiftedChildren =
                children
                |> List.map (fun grid ->
                    { grid with
                        cells =
                            grid.cells
                            |> List.map (fun cell ->
                                { cell with
                                    metrics = shiftMetrics cell.metrics
                                    widget = shiftWidget dx dy cell.widget
                                })
                    })

            PositionedGridWidget(border, borderColor, shiftMetrics metrics, shiftedChildren)
        | PositionedDepthWidget(index, overflow, zAlign, gap, metrics, children) ->
            PositionedDepthWidget(index, overflow, zAlign, gap, shiftMetrics metrics, children)
        | PositionedBoxWidget(width, height, overflow, border, borderColor, align, paddingV, paddingH, metrics, children) ->
            PositionedBoxWidget(
                width,
                height,
                overflow,
                border,
                borderColor,
                align,
                paddingV,
                paddingH,
                shiftMetrics metrics,
                children
            )
        | PositionedBlockWidget(width,
                                height,
                                overflow,
                                border,
                                borderColor,
                                name,
                                align,
                                paddingV,
                                paddingH,
                                metrics,
                                children) ->
            PositionedBlockWidget(
                width,
                height,
                overflow,
                border,
                borderColor,
                name,
                align,
                paddingV,
                paddingH,
                shiftMetrics metrics,
                children
            )
        | PositionedTerminalWidget(width, height, foreground, background, xAlign, yAlign, win, tab, metrics, children) ->
            PositionedTerminalWidget(
                width,
                height,
                foreground,
                background,
                xAlign,
                yAlign,
                win,
                tab,
                shiftMetrics metrics,
                children
            )
        | PositionedProgressWidget(tp, v, m, w, h, str, metrics) ->
            PositionedProgressWidget(tp, v, m, w, h, str, shiftMetrics metrics)

        | PositionedEscapeWidget(esc, seq, multi, metrics) ->
            PositionedEscapeWidget(esc, seq, multi, shiftMetrics metrics)

        | PositionedNotificationWidget(text, f, t, foc, urg, sound, m) ->
            PositionedNotificationWidget(text, f, t, foc, urg, sound, shiftMetrics m)

        | PositionedFrameWidget(fw, fc, w, h, overflow, align, paddingV, paddingH, metrics, children) ->
            PositionedFrameWidget(fw, fc, w, h, overflow, align, paddingV, paddingH, shiftMetrics metrics, children)


    let private alignOffset containerSize childSize alignOption =
        match alignOption with
        | Some Start
        | None -> 0
        | Some Center -> (containerSize - childSize) / 2
        | Some End -> containerSize - childSize

    let private joinRowsHorizontally rowLists =
        if List.isEmpty rowLists then
            []
        else
            let maxRows = rowLists |> List.map List.length |> List.max

            [
                for rowIndex in 0 .. maxRows - 1 do
                    rowLists
                    |> List.collect (fun rows -> if rowIndex < List.length rows then rows.[rowIndex] else [])
            ]

    let rec private collectCellRows widget =
        match widget with
        | CellWidget _ -> [ [ widget ] ]
        | RowWidget(_, _, _, _, _, children) ->
            children
            |> List.map collectCellRows
            |> joinRowsHorizontally
            |> List.filter (fun row -> not (List.isEmpty row))
        | ColumnWidget(_, _, _, _, _, children)
        | DepthWidget(_, _, _, _, children)
        | BoxWidget(_, _, _, _, _, _, _, _, children)
        | BlockWidget(_, _, _, _, _, _, _, _, _, children)
        | TerminalWidget(_, _, _, _, _, _, _, _, children) -> children |> List.collect collectCellRows
        | _ -> []

    let private collectCellRowsFromChildren widgets = widgets |> List.collect collectCellRows

    let private skipLast list =
        if List.isEmpty list then
            []
        else
            List.take (List.length list - 1) list

    let private distributeExtraSpace dimensions extra =
        if extra <= 0 || List.isEmpty dimensions then
            dimensions
        else
            let allButLast = List.take (List.length dimensions - 1) dimensions
            let last = List.last dimensions
            allButLast @ [ last + extra ]

    let private metricsOf widget =
        match widget with
        | PositionedCharWidget(_, m)
        | PositionedCursorWidget(_, _, _, _, m)
        | PositionedHrWidget(_, _, _, _, m)
        | PositionedSpinnerWidget(_, _, _, _, _, _, m)
        | PositionedTextWidget(_, _, _, _, _, m)
        | PositionedFragWidget(_, _, _, _, _, m)
        | PositionedTitleWidget(_, _, _, _, _, _, _, m)
        | PositionedTinyWidget(_, _, _, _, _, _, m)
        | PositionedRowWidget(_, _, _, _, _, m, _)
        | PositionedColumnWidget(_, _, _, _, _, m, _)
        | PositionedCellWidget(m, _)
        | PositionedGridWidget(_, _, m, _)
        | PositionedBoxWidget(_, _, _, _, _, _, _, _, m, _)
        | PositionedBlockWidget(_, _, _, _, _, _, _, _, _, m, _)
        | PositionedTerminalWidget(_, _, _, _, _, _, _, _, m, _)
        | PositionedProgressWidget(_, _, _, _, _, _, m)
        | PositionedEscapeWidget(_, _, _, m)
        | PositionedDepthWidget(_, _, _, _, m, _)
        | PositionedFrameWidget(_, _, _, _, _, _, _, _, m, _)
        | PositionedNotificationWidget(_, _, _, _, _, _, m) -> m

    // all encapsulating components needs to be matched in these two functions
    // ? Dont forget.
    let private totalWidth widget =
        let metrics = metricsOf widget

        match widget with
        | PositionedBoxWidget(_, _, _, border, _, _, _, _, m, _) when border <> NoBorder -> m.w + 2
        | PositionedBlockWidget(_, _, _, border, _, _, _, _, _, m, _) when border <> NoBorder -> m.w + 2
        | PositionedFrameWidget(_, _, w, h, _, _, _, _, m, _) -> m.w + 2
        | PositionedDepthWidget(_, _, _, _, m, _) -> m.w
        | PositionedProgressWidget(_, value, maxi, _, _, str, m) ->
            match str with
            | None -> m.w
            | Some show ->
                match show with
                | "true" -> m.w + 2 + Utils.numberLength ((int) (Utils.regrade3 (maxi, value)))
                | "false" -> m.w
                | _ -> failwith $"Caso não abrangível para um booleano: '{str}'"
        | _ -> metrics.w

    let private totalHeight widget =
        let metrics = metricsOf widget

        match widget with
        | PositionedBoxWidget(_, _, _, border, _, _, _, _, m, _) when border <> NoBorder -> m.h + 2
        | PositionedBlockWidget(_, _, _, border, _, _, _, _, _, m, _) when border <> NoBorder -> m.h + 2
        | PositionedFrameWidget(_, _, _, _, _, _, _, _, m, _) -> m.h + 2
        | PositionedDepthWidget(_, _, _, _, m, _) -> m.h
        | _ -> metrics.h

    let renderedSize widgets =
        let width =
            widgets
            |> List.map (fun widget ->
                let metrics = metricsOf widget
                metrics.x + totalWidth widget)
            |> List.fold max 0

        let height =
            widgets
            |> List.map (fun widget ->
                let metrics = metricsOf widget
                metrics.y + totalHeight widget)
            |> List.fold max 0

        max 1 width, max 1 height

    (*ESCAPE ELEMENT MESS*)
    let flowAdvance (widget: PositionedWidget) =
        match widget with
        | PositionedEscapeWidget(_, seq, multi, _) ->
            resolveEscapeMetrics (seq, multi)
        | _ -> (totalWidth widget, totalHeight widget)

    let flowWidth (widget: PositionedWidget) = fst (flowAdvance widget)
    let flowHeight (widget: PositionedWidget) = snd (flowAdvance widget)

    (* RECURSIVE LAYOUT WIDGET MAIN RESOLVER *)
    let rec private layoutWidget widget parentWidth parentHeight =
        match widget with
        (* Layout logic for each widget type                   *)
        (* Chamada recursiva até calcular a ultima geração     *)
        | CursorWidget(sh, blk, clr, v) -> PositionedCursorWidget(sh, blk, clr, v, { x = 0; y = 0; w = 0; h = 0 })
        | ProgressWidget(tp, value, maxi, width, height, show: string option) ->
            let resolvedWidth = resolveDimension width parentWidth maxi
            let resolvedHeight = max 1 lineHeight

            PositionedProgressWidget(
                tp,
                value,
                maxi,
                width,
                height,
                show,
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                }
            )
        | HrWidget(ori,oftype,  width: Dimension, height) ->
            let resolvedWidth = resolveDimension width parentWidth 5
            let resolvedHeight = max 1 lineHeight

            PositionedHrWidget(
                ori,
                oftype,
                width,
                height,
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                }
            )
        | SpinnerWidget(types, interval, duration, completed, fg, bg) ->
            let w = Spinner.maxFrameWidth types
            let h = lineHeight
            PositionedSpinnerWidget(types, interval, duration, completed, fg, bg, { x = 0; y = 0; w = w; h = h })
        | TextWidget(text, fg, bg, font, url) ->
            let w, h = calculateTextMetrics text

            PositionedTextWidget(
                text,
                fg,
                bg,
                font,
                url,
                {
                    x = 0
                    y = 0
                    w = w * charWidth
                    h = max lineHeight h
                }
            )
        | FragWidget(text, fg, bg, font, url) ->
            let w, h = calculateTextMetrics text

            PositionedTextWidget(
                text,
                fg,
                bg,
                font,
                url,
                {
                    x = 0
                    y = 0
                    w = w * charWidth
                    h = max lineHeight h
                }
            )

        | TitleWidget(text, ori, sh, ss, fg, bg, f) ->
            let finalOri = matchTitleType ori
            let shadow = matchShadowType sh
            let shadow_style = matchBorderOption ss |> Option.defaultValue Single

            let translatedText = translateTextToTitle text finalOri shadow shadow_style
            let w, h = calculateTextMetrics translatedText

            PositionedTitleWidget(
                translatedText,
                finalOri,
                shadow,
                Some shadow_style,
                fg,
                bg,
                f,
                { x = 0; y = 0; w = w; h = h }
            )

        | TinyWidget(text, pos, fg, bg, font, url) ->
            let w, h = calculateTextMetrics text
            let position = matchTinyPosition pos
            PositionedTinyWidget(text, position, fg, bg, font, url, { x = 0; y = 0; w = w; h = h })

        | EscapeWidget(seq, multi) ->
            let w, h = resolveEscapeMetrics (seq, multi)
            let esc = Escape.concatEscapes (seq, multi)
            PositionedEscapeWidget(esc, seq, multi, { x = 0; y = 0; w = w; h = h })

        | RowWidget(width, overflow, border, gap, align, children) ->
            let positionedChildren =
                children |> List.map (fun child -> layoutWidget child None None)

            let childWidths = positionedChildren |> List.map flowWidth
            let childHeights = positionedChildren |> List.map totalHeight

            let totalChildWidth =
                if List.isEmpty childWidths then
                    0
                else
                    List.sum childWidths + gap * (List.length childWidths - 1)

            let maxChildHeight =
                if List.isEmpty childHeights then
                    0
                else
                    List.max childHeights

            let availableWidth =
                match align, parentWidth with
                | Some Center, Some width
                | Some End, Some width -> width
                | _ -> totalChildWidth

            let resolvedWidth = resolveDimension width parentWidth availableWidth

            let overflowHeight =
                match overflow with
                | OverflowValues.Break
                | OverflowValues.Wrap when resolvedWidth > 0 && totalChildWidth > resolvedWidth ->
                    (totalChildWidth + resolvedWidth - 1) / resolvedWidth
                | _ -> maxChildHeight

            let resolvedHeight = max lineHeight (max maxChildHeight overflowHeight)

            let positionedChildren =
                let groupOffset = max 0 (alignOffset resolvedWidth totalChildWidth align)

                let rec place children xOffset acc =
                    match children with
                    | [] -> List.rev acc
                    | child :: rest ->
                        let positioned = shiftWidget (groupOffset + xOffset) 0 child
                        let nextX = xOffset + totalWidth child + gap
                        place rest nextX (positioned :: acc)

                place positionedChildren 0 []

            PositionedRowWidget(
                width,
                overflow,
                border,
                gap,
                align,
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                },
                positionedChildren
            )
        | ColumnWidget(width, overflow, border, gap, yAlign, children) ->
            let measuredChildren =
                children |> List.map (fun child -> layoutWidget child None None)

            let childWidths = measuredChildren |> List.map totalWidth
            let childHeights = measuredChildren |> List.map flowHeight

            let maxChildWidth = if List.isEmpty childWidths then 0 else List.max childWidths

            let totalChildHeight =
                if List.isEmpty childHeights then
                    0
                else
                    List.sum childHeights + gap * (List.length childHeights - 1)

            let resolvedWidth = resolveDimension width parentWidth maxChildWidth
            let resolvedHeight = max totalChildHeight (defaultArg parentHeight totalChildHeight)

            let positionedChildren =
                children
                |> List.map (fun child -> layoutWidget child (Some resolvedWidth) parentHeight)

            let positionedChildren =
                let groupOffset = alignOffset resolvedHeight totalChildHeight yAlign

                let rec place children yOffset acc =
                    match children with
                    | [] -> List.rev acc
                    | child :: rest ->
                        let childFlowHeight = flowHeight child
                        let positioned = shiftWidget 0 (groupOffset + yOffset) child

                        place rest (yOffset + childFlowHeight + gap) (positioned :: acc)

                place positionedChildren 0 []

            PositionedColumnWidget(
                width,
                overflow,
                border,
                gap,
                yAlign,
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                },
                positionedChildren
            )
        | DepthWidget(index, overflow, zAlign, gap, children) ->
            let positionedChildren =
                children |> List.map (fun child -> layoutWidget child None None)

            let childWidths = positionedChildren |> List.map totalWidth
            let childHeights = positionedChildren |> List.map totalHeight
            let resolvedWidth = if List.isEmpty childWidths then 0 else List.max childWidths

            let resolvedHeight =
                if List.isEmpty childHeights then
                    0
                else
                    List.max childHeights

            PositionedDepthWidget(
                index,
                overflow,
                zAlign,
                gap,
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                },
                positionedChildren
            )
        | CellWidget(children) ->
            let positionedChildren =
                children |> List.map (fun child -> layoutWidget child None None)

            let childWidths = positionedChildren |> List.map totalWidth
            let childHeights = positionedChildren |> List.map totalHeight
            let resolvedWidth = if List.isEmpty childWidths then 0 else List.max childWidths

            let resolvedHeight =
                if List.isEmpty childHeights then
                    0
                else
                    List.max childHeights

            let positionedChildren =
                positionedChildren
                |> List.map (fun child ->
                    let childTotalWidth = totalWidth child
                    let childTotalHeight = totalHeight child
                    let xOffset = alignOffset resolvedWidth childTotalWidth None
                    let yOffset = alignOffset resolvedHeight childTotalHeight None
                    shiftWidget xOffset yOffset child)

            PositionedCellWidget(
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                },
                positionedChildren
            )
        | BoxWidget(width, height, overflow, border, borderColor, align, paddingV, paddingH, children) ->
            match layoutCellGrid children width parentWidth height parentHeight border borderColor with
            | Some grid ->
                let gridContentWidth =
                    match grid with
                    | PositionedGridWidget(_, _, m, _) -> m.w
                    | _ -> 0

                let gridContentHeight =
                    match grid with
                    | PositionedGridWidget(_, _, m, _) -> m.h
                    | _ -> 0

                let resolvedContentWidth = resolveDimension width parentWidth gridContentWidth
                let resolvedContentHeight = resolveDimension height parentHeight gridContentHeight

                let positionedGrid = shiftWidget paddingH paddingV grid

                PositionedBoxWidget(
                    width,
                    height,
                    overflow,
                    border,
                    borderColor,
                    align,
                    paddingV,
                    paddingH,
                    {
                        x = 0
                        y = 0
                        w = resolvedContentWidth + paddingH * 2
                        h = resolvedContentHeight + paddingV * 2
                    },
                    [ positionedGrid ]
                )
            | None ->
                let measuredChildren =
                    children |> List.map (fun child -> layoutWidget child parentWidth None)

                let childWidths = measuredChildren |> List.map totalWidth
                let childHeights = measuredChildren |> List.map flowHeight

                let maxChildWidth = if List.isEmpty childWidths then 0 else List.max childWidths

                let totalChildHeight =
                    if List.isEmpty childHeights then
                        0
                    else
                        List.max childHeights

                let resolvedContentWidth = resolveDimension width parentWidth maxChildWidth

                let overflowHeight =
                    match overflow, height, resolvedContentWidth with
                    | (OverflowValues.Break | OverflowValues.Wrap), Auto, w when w > 0 && maxChildWidth > w ->
                        max totalChildHeight ((maxChildWidth + w - 1) / w)
                    | _ -> totalChildHeight

                let resolvedContentHeight = resolveDimension height parentHeight overflowHeight

                let availableWidth = max 0 (resolvedContentWidth - paddingH * 2)

                let positionedChildren =
                    children
                    |> List.map (fun child ->
                        layoutWidget child (Some resolvedContentWidth) (Some resolvedContentHeight))

                let positionedChildren =
                    positionedChildren
                    |> List.map (fun child ->
                        let childTotalWidth = totalWidth child
                        let xOffset = paddingH + alignOffset availableWidth childTotalWidth align
                        shiftWidget xOffset paddingV child)

                PositionedBoxWidget(
                    width,
                    height,
                    overflow,
                    border,
                    borderColor,
                    align,
                    paddingV,
                    paddingH,
                    {
                        x = 0
                        y = 0
                        w = resolvedContentWidth + paddingH * 2
                        h = resolvedContentHeight + paddingV * 2
                    },
                    positionedChildren
                )
        | BlockWidget(width, height, overflow, border, borderColor, name, align, paddingV, paddingH, children) ->
            let titleWidth =
                match name with
                | Some t -> t.Length
                | None -> 0

            match layoutCellGrid children width parentWidth height parentHeight border borderColor with
            | Some grid ->
                let gridContentWidth =
                    match grid with
                    | PositionedGridWidget(_, _, m, _) -> m.w
                    | _ -> 0

                let gridContentHeight =
                    match grid with
                    | PositionedGridWidget(_, _, m, _) -> m.h
                    | _ -> 0

                let contentWidth = max gridContentWidth titleWidth
                let resolvedContentWidth = resolveDimension width parentWidth contentWidth
                let resolvedContentHeight = resolveDimension height parentHeight gridContentHeight

                let positionedGrid =
                    match grid with
                    | PositionedGridWidget(_, _, _, _) as g -> g
                    | _ -> grid

                let gridChild =
                    shiftWidget
                        (paddingH + alignOffset resolvedContentWidth gridContentWidth align)
                        paddingV
                        positionedGrid

                PositionedBlockWidget(
                    width,
                    height,
                    overflow,
                    border,
                    borderColor,
                    name,
                    align,
                    paddingV,
                    paddingH,
                    {
                        x = 0
                        y = 0
                        w = resolvedContentWidth + paddingH * 2
                        h = resolvedContentHeight + paddingV * 2
                    },
                    [ gridChild ]
                )
            | None ->
                let measuredChildren =
                    children |> List.map (fun child -> layoutWidget child parentWidth None)

                let childWidths = measuredChildren |> List.map totalWidth
                let childHeights = measuredChildren |> List.map totalHeight
                let maxChildWidth = if List.isEmpty childWidths then 0 else List.max childWidths
                let contentWidth = max maxChildWidth titleWidth

                let totalChildHeight =
                    if List.isEmpty childHeights then
                        0
                    else
                        List.max childHeights

                let resolvedContentWidth = resolveDimension width parentWidth contentWidth
                let resolvedContentHeight = resolveDimension height parentHeight totalChildHeight
                let availableWidth = max 0 (resolvedContentWidth - paddingH * 2)

                let positionedChildren =
                    children
                    |> List.map (fun child ->
                        layoutWidget child (Some resolvedContentWidth) (Some resolvedContentHeight))
                    |> List.map (fun child ->
                        let childTotalWidth = totalWidth child
                        let xOffset = paddingH + alignOffset availableWidth childTotalWidth align
                        shiftWidget xOffset paddingV child)

                PositionedBlockWidget(
                    width,
                    height,
                    overflow,
                    border,
                    borderColor,
                    name,
                    align,
                    paddingV,
                    paddingH,
                    {
                        x = 0
                        y = 0
                        w = resolvedContentWidth + paddingH * 2
                        h = resolvedContentHeight + paddingV * 2
                    },
                    positionedChildren
                )
        | TerminalWidget(width, height, foreground, background, alignX, alignY, windowT, tabT, children) ->
            let cmd = getLayoutViewport ()

            let positionedChildren =
                children
                |> List.map (fun child -> layoutWidget child (Some cmd.SafeWidth) (Some cmd.SafeHeight))

            let resolvedWidth = resolveDimension width (Some cmd.SafeWidth) cmd.SafeWidth
            let resolvedHeight = resolveDimension height (Some cmd.SafeHeight) cmd.SafeHeight

            // não possui direção de fluxo própria: filhos diretos (sem <row>/<column>)
            // são posicionados na mesma origem e se sobrepõem, como um <layer>/<cell>.
            let positionedChildren =
                positionedChildren
                |> List.map (fun child ->
                    let childTotalWidth = totalWidth child
                    let childTotalHeight = totalHeight child
                    let xOffset = alignOffset resolvedWidth childTotalWidth alignX
                    let yOffset = alignOffset resolvedHeight childTotalHeight alignY
                    shiftWidget xOffset yOffset child)

            PositionedTerminalWidget(
                width,
                height,
                foreground,
                background,
                alignX,
                alignY,
                windowT,
                tabT,
                {
                    x = 0
                    y = 0
                    w = resolvedWidth
                    h = resolvedHeight
                },
                positionedChildren
            )

        | NotificationWidget(text, from, urgency, title, focus, sound) ->
            let parseFocus focus =
                match focus with
                | "true"  -> true
                | "false" -> false
                | _       -> failwith $"Invalid value for 'focus': {focus}"
            let finalFocus = parseFocus focus

            let finalUrgency = matchUrgency urgency
            let finalSound = matchSound sound

            

            PositionedNotificationWidget(
                text,
                from,
                title,
                finalFocus,
                finalUrgency,
                finalSound,
                {
                    x = 0
                    y = 0
                    w = 0
                    h = 0
                }
            )

        | FrameWidget(tp, fc, width, height, overflow, align, paddingV: int, paddingH: int, children) ->
            let measuredChildren =
                children |> List.map (fun child -> layoutWidget child None None)

            let childWidths = measuredChildren |> List.map totalWidth
            let childHeights = measuredChildren |> List.map totalHeight

            let maxChildWidth = if List.isEmpty childWidths then 0 else List.max childWidths

            let totalChildHeight =
                if List.isEmpty childHeights then
                    0
                else
                    List.max childHeights

            let resolvedContentWidth = resolveDimension width parentWidth maxChildWidth
            let resolvedContentHeight = resolveDimension height parentHeight totalChildHeight

            let availableWidth = max 0 (resolvedContentWidth - paddingH * 2)

            let positionedChildren =
                children
                |> List.map (fun child -> layoutWidget child (Some resolvedContentWidth) (Some resolvedContentHeight))
                |> List.map (fun child ->
                    let childTotalWidth = totalWidth child
                    let xOffset = paddingH + alignOffset availableWidth childTotalWidth align
                    shiftWidget xOffset paddingV child)

            PositionedFrameWidget(
                tp,
                fc,
                width,
                height,
                overflow,
                align,
                paddingV,
                paddingH,
                {
                    x = 0
                    y = 0
                    w = resolvedContentWidth + paddingH * 2
                    h = resolvedContentHeight + paddingV * 2
                },
                positionedChildren
            )

        | CharWidget(codename) ->
            let w = charWidth
            let h = lineHeight
            PositionedCharWidget(codename, { x = 0; y = 0; w = w; h = h })

        // failsafe for unimplemented widget types
        | _ -> failwith $"Layout for widget type '{widget.GetType().Name}' is not implemented yet."

    and private layoutCellGrid children width parentWidth height parentHeight border borderColor =
        let rows = collectCellRowsFromChildren children

        if List.isEmpty rows then
            None
        else
            let cols = rows |> List.map List.length |> List.max

            let cellLayouts =
                rows
                |> List.map (fun row -> row |> List.map (fun cell -> layoutWidget cell None None))

            let columnWidths =
                [
                    for col in 0 .. cols - 1 do
                        let widths =
                            cellLayouts
                            |> List.choose (fun row ->
                                if col < List.length row then
                                    Some(totalWidth row.[col])
                                else
                                    None)

                        if List.isEmpty widths then 0 else List.max widths
                ]

            let rowHeights =
                cellLayouts
                |> List.map (fun row ->
                    let heights = row |> List.map totalHeight
                    if List.isEmpty heights then 0 else List.max heights)

            let separatorCountX = max 0 (cols - 1)
            let separatorCountY = max 0 (List.length rowHeights - 1)
            let baseWidth = List.sum columnWidths + separatorCountX
            let baseHeight = List.sum rowHeights + separatorCountY

            let resolvedWidth = resolveDimension width parentWidth baseWidth
            let resolvedHeight = resolveDimension height parentHeight baseHeight

            let finalColumnWidths =
                let extra = resolvedWidth - baseWidth
                let initial = columnWidths
                distributeExtraSpace initial extra

            let finalRowHeights =
                let extra = resolvedHeight - baseHeight
                distributeExtraSpace rowHeights extra

            let columnOffsets =
                finalColumnWidths
                |> List.mapi (fun index _ -> List.sum (List.take index finalColumnWidths) + index)

            let rowOffsets =
                finalRowHeights
                |> List.mapi (fun index _ -> List.sum (List.take index finalRowHeights) + index)

            let gridCells =
                cellLayouts
                |> List.mapi (fun rowIndex row ->
                    row
                    |> List.mapi (fun colIndex cellWidget ->
                        let x = columnOffsets.[colIndex]
                        let y = rowOffsets.[rowIndex]
                        let width = finalColumnWidths.[colIndex]
                        let height = finalRowHeights.[rowIndex]

                        let shifted =
                            let childWidth = totalWidth cellWidget
                            let childHeight = totalHeight cellWidget
                            let xOffset = alignOffset width childWidth None
                            let yOffset = alignOffset height childHeight None
                            shiftWidget xOffset yOffset cellWidget

                        {
                            col = colIndex
                            row = rowIndex
                            metrics = { x = x; y = y; w = width; h = height }
                            widget = shifted
                        }))
                |> List.collect id

            let verticalSeparators =
                finalColumnWidths
                |> skipLast
                |> List.mapi (fun index _ -> List.sum (List.take (index + 1) finalColumnWidths) + index)

            let horizontalSeparators =
                finalRowHeights
                |> skipLast
                |> List.mapi (fun index _ -> List.sum (List.take (index + 1) finalRowHeights) + index)

            let separators =
                [
                    yield! verticalSeparators |> List.map VerticalSeparator
                    yield! horizontalSeparators |> List.map HorizontalSeparator
                ]

            let layout =
                {
                    cols = cols
                    rows = List.length rowHeights
                    cells = gridCells
                    separators = separators
                }

            Some(
                PositionedGridWidget(
                    border,
                    borderColor,
                    {
                        x = 0
                        y = 0
                        w = resolvedWidth
                        h = resolvedHeight
                    },
                    [ layout ]
                )
            )

    (* MAIN CALLER *)
    let layoutTree widgets =
        widgets |> List.map (fun widget -> layoutWidget widget None None)
