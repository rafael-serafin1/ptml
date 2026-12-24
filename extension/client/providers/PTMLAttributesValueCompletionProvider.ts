import * as vscode from "vscode";

export const align = [
    "left",
    "center",
    "right"
];

export const borders = [
    "single",
    "double",
    "bold",
    "strange",
    "classic",
    "rounded",
    "ascii",
    "borderless",
    "none"
]

export const colors = [
    "white",
    "lightgray",   
    "gray",   
    "black",
    "red",
    "fire",
    "green",
    "limegreen",   
    "yellow",   
    "gold",
    "blue",
    "cyan",
    "purple",
    "lilac",   
    "crystal",
    "lightblue"
];

export const basicColors = [
    "white",
    "black",
    "teal",
    "pink",
    "purple",
    "green",
    "red",
    "yellow",
    "blue",
    "orange"
]

export const fonts = [
    "none",
    "bold",
    "dim",
    "italic",
    "underline",
    "slow-blink",
    "rapid-blink",
    "reverse",
    "conceal",
    "strike-through",
    "overline",
    "double-underline"
]

export const overflow = [
    "break",
    "wrap",
    "cut",
    "clip"
]

export const NaNValuesInNumericAttrs = [
    "auto",
    "N%"
]
export const nums = [
    "0",
    "-1",
    "-2"
]

export const encoding = [
    "UTF-8",
    "UTF-16",
    "UTF-32",
    "ASCII"
]

export const spinners = [
    "braille",
    "dots",
    "waiting",
    "burger",
    "beam",
    "ascii",
    "circle",
    "square",
    "arrow",
    "bounce",
    "moon",
    "fill"
]

export const completed = [
    "check",
    "error",
    "cog",
    "star",
    "bright"
]

export const ori = [
    "vertical",
    "horizontal"
]

export const progressType = [
    "blocks",
    "dots",
    "square",
    "tiny-square",
    "rhombus"
]

export const boolean = [
    "true",
    "false"
]

export const escapesSequence = [
    "new-line",
    "break",
    "horizontal-tab",
    "vertical-tab",
    "audible-bell",
    "backspace",
    "form-feed",
    "carriage-return"
]

export const frameworks = [
    "cubic",
    "arrow",
    "dots",
    "photograph",
    "picture",
    "bold",
    "pixels",
    "point",
    "border",
    "ascii",
    "pythagoras"
]

export const shape = [
    "block",
    "underline",
    "bar"
]

export const cursorColor = [
    "red",
    "green",
    "blue",
    "purple",
    "pink",
    "white",
    "black",
    "yellow",
    "teal"
]

export const consoleInstance = [
    "default",
    "clear"
]

export const ofstyles = [
    "bullet",
    "enum",
    "unorder",
    "lower-alphabet",
    "upper-alphabet"
]

export const charcodiname = [
    "copyright",
    "rights-reserved",
    "trade-mark",
    "service-mark",
    "phonogram",
    "celsius",
    "fahrenheit",
    "number",
    "section",
    "nul",
    "esc",
    "del",
    "infinite",
    "integral",
    "empty"
]

export const contentHandlers = [
    "clipboard",
    "primary",
    "secondary"
]

export const shadows = [
    "none",
    "left",
    "right",
    "top",
    "bottom"
]

export const shadowStyles = [
    "single",
    "double",
    "bold",
    "strange",
    "classic",
    "rounded",
    "ascii"
]

export const positionValues = [
    "super",
    "sub"
]

export const notifSounds = [
    "system",
    "silent",
    "error",
    "warn",
    "warning",
    "info",
    "question",
    "custom"
]

export const notifScopeStyle =[
    "terminal",
    "markdown"
]

export const executeMethod = [
    "seq",
    "async"
]

export const ofvalues = [
    "minus",
    "equals",
    "underline",
    "three-dots",
    "four-dots"
]

export class PTMLAttributeValueCompletionProvider
    implements vscode.CompletionItemProvider {

    private readonly attributeValues: Record<string, string[]> = {
        "terminal-resize": [
            "reflow",
            "static",
            "clip"
        ],
        "console-instance": consoleInstance,

        encoding: encoding,
        border: borders,
        font: fonts,
        foreground: colors,
        background: colors,
        "border-color": colors,

        align: align,
        "x-align": align,
        "y-align": align,
        "z-align": align,
        
        overflow: overflow,
        
        width: NaNValuesInNumericAttrs,
        height: NaNValuesInNumericAttrs,
        padding: NaNValuesInNumericAttrs,
        index: nums && NaNValuesInNumericAttrs,
        id: [],
        snippet: [],
        content: contentHandlers,
        extends: [],

        type: spinners,
        interval: [],
        duration: [],
        completed: completed,
        orientation: ori,
        
        'show-value': boolean,
        style: progressType,
        sequence: escapesSequence,

        framework: frameworks,
        "frame-color": colors,

        shape: shape,
        color: cursorColor,
        visible: boolean,
        blink: boolean,
        
        url: [""],
        src: [""],
        'root-limit': [""],
        
        ofstyle: ofstyles,
        before: [],
        after: [],

        codename: charcodiname,
        "icon-name": [],
        "window-title": [],

        shadow: shadows,
        "shadow-style": shadowStyles,
        position: positionValues,

        focus: boolean,
        "scope-style": notifScopeStyle,
        sound: notifSounds,
        from: [""],
        title: [""],

        defer: boolean,
        "execute-method": executeMethod,
        of: ofvalues,
        override: boolean
    };

    provideCompletionItems(document: vscode.TextDocument, position: vscode.Position): vscode.CompletionItem[] {

        const line = document.lineAt(position.line).text;
        const beforeCursor = line.substring(0, position.character);

        const snippetAttributeMatch = beforeCursor.match(/(?:^|\s)(snippet|extends)="([^"]*)$/);

        if (snippetAttributeMatch) {
            const attribute = snippetAttributeMatch[1];

            return this.getSnippetIds(document)
                .map(id => {
                    const item = new vscode.CompletionItem(
                        id,
                        vscode.CompletionItemKind.Reference
                    );

                    item.insertText = id;
                    item.detail = `snippet id (${attribute})`;

                    return item;
                });
        }

        for (const [attribute, values] of Object.entries(this.attributeValues)) {

            const regex = new RegExp(`${attribute}="[^"]*$`);

            if (regex.test(beforeCursor)) {

                return values.map(value => {

                    const item = new vscode.CompletionItem(
                        value,
                        vscode.CompletionItemKind.EnumMember
                    );

                    item.insertText = value;
                    item.detail = `${attribute} value`;

                    return item;
                });
            }
        }

        return [];
    }

    private getSnippetIds(document: vscode.TextDocument): string[] {
        const text = document.getText();
        const snippetIds = new Set<string>();
        const snippetRegex = /<\s*snippet\b[^>]*?\bid\s*=\s*(["'])(.*?)\1/gi;
        let match: RegExpExecArray | null;

        while ((match = snippetRegex.exec(text)) !== null) {
            const id = match[2].trim();

            if (id) {
                snippetIds.add(id);
            }
        }

        return Array.from(snippetIds);
    }
}