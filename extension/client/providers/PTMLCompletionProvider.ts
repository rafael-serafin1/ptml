import * as vscode from "vscode";

interface PTMLTag {
    name: string;
    snippet: string;
    documentation: string;
}

export class PTMLCompletionProvider
    implements vscode.CompletionItemProvider {

    provideCompletionItems(
        document: vscode.TextDocument,
        position: vscode.Position
    ): vscode.CompletionItem[] {

        const line = document.lineAt(position.line).text;
        const beforeCursor = line.substring(0, position.character);

        const tagOpenMatch = beforeCursor.match(/<(\w*)$/);

        if (!tagOpenMatch) {
            return [];
        }

        const partial = tagOpenMatch[1];

        const tags: PTMLTag[] = [
            {
                name: "text",
                snippet: 'text>$0</text',
                documentation: '<text>|</text>'
            },
            {
                name: "cell",
                snippet: 'cell>$0</cell',
                documentation: '<cell>|</cell>'
            },
            {
                name: "box",
                snippet: 'box>$0</box',
                documentation: '<box>|</box>'
            },
            {
                name: "block",
                snippet: 'block title="$1">$0</block',
                documentation: '<block title="...">|</block>'
            },
            {
                name: "row",
                snippet: 'row>$0</row',
                documentation: '<row>|</row>'
            },
            {
                name: "column",
                snippet: 'column>$0</column',
                documentation: '<column>|</column>'
            },
            {
                name: "layer",
                snippet: 'layer index="$1">$0</layer',
                documentation: '<layer index="...">|</layer>'
            },
            {
                name: "snippet",
                snippet: 'snippet id="$1">$0</snippet',
                documentation: '<snippet id="...">|</snippet>'
            },
            {
                name: "frag",
                snippet: 'frag>$0</frag',
                documentation: '<frag>|</frag>',
            },
            {
                name: "spinner",
                snippet: 'spinner type="$1" interval="$2" duration="$3" completed="$4"/',
                documentation: '<spinner type="..." interval="..." duration="..." completed="..." />'
            },
            {
                name: "hr",
                snippet: 'hr orientation="$1"/',
                documentation: '<hr orientation="..." />'
            },
            {
                name: "progress",
                snippet: 'progress value="$0" max="$1" /',
                documentation: '<progress value="$0" max="$1" />'
            },
            {
                name: "escape",
                snippet: 'escape sequence="$0" /',
                documentation: '<escape sequence="$0" />'
            },
            {
                name: "frame",
                snippet: 'frame>$1</frame',
                documentation: '<frame>|</frame>'
            }, 
            {
                name: "cursor",
                snippet: 'cursor',
                documentation: '<cursor shape="$0" />'
            },
            {
                name: "tree",
                snippet: 'tree src="$0" />',
                documentation: '<tree src="$0" root-limit="$1" />'
            },
            {
                name: "list",
                snippet: 'list ofstyle="$0"></list',
                documentation: '<list ofstyle="$0" before="" after="">|</list>'
            },
            {
                name: "char",
                snippet: 'char codename="$0" /',
                documentation: '<char codename="|" />'
            },
            {
                name: "tiny",
                snippet: 'tiny>$0</tiny',
                documentation: '<tiny>|</tiny>'
            },
            {
                name: "title",
                snippet: 'title>$0</title',
                documentation: '<title>|</title>'
            },
            {
                name: "notification",
                snippet: 'notification>$0</notification',
                documentation: "<notification>|</notification>"
            },
            {
                name: "code",
                snippet: 'code>$0</code',
                documentation: "<code>|</code>"
            }
        ];
        const filtered = tags.filter(t => t.name.startsWith(partial));

        return filtered.map(tag => {
            const item = new vscode.CompletionItem(
                tag.name,
                vscode.CompletionItemKind.Class
            );

            item.detail = "PTML Widget";
            item.documentation = tag.documentation;
            item.insertText = new vscode.SnippetString(tag.snippet);
            item.range = new vscode.Range(
                position.line,
                position.character - partial.length,
                position.line,
                position.character
            );

            return item;
        });
    }
}