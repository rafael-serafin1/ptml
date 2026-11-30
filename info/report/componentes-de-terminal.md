# Catálogo de componentes de terminal para o PTML

**Data da pesquisa:** 30 de novembro de 2026

## 1. Escopo e método

Este relatório reúne componentes recorrentes em interfaces de terminal (CLI, TUI e renderização de saída), com base em documentação oficial e em projetos consolidados. Não afirma que exista uma taxonomia universal: diferentes projetos usam nomes diferentes para objetos equivalentes.

As conclusões locais foram verificadas no repositório antes das recomendações:

- A sintaxe já documentada pelo projeto está em [brainstorm.md](../utilities/intel/brainstorm.md).
- Os componentes reconhecidos pelo estado atual do código estão em [PTML/PTML.Src/components/elements/](../../PTML/PTML.Src/components/elements/).
- A documentação define elementos concretos e abstratos em [copilot-instructions.md](../../.github/copilot-instructions.md).
- A implementação já possui `<spinner>`, `<progress>`, `<frame>` e `<tree>`.
- Não existe implementação ou menção confirmada de `<pager>` no repositório pesquisado.

### Convenções deste relatório

- **Implementado**: existe código relacionado e o elemento é citável pelo projeto.
- **Documentado, não confirmado**: aparece no brainstorm/README, mas o código não prova o comportamento.
- **Proposta**: nome e sintaxe sugeridos para discussão; não são especificação do PTML.
- **Exemplo ilustrativo**: mostre a intenção de uso sem afirmar que os atributos são oficiais.

Todas as tags novas abaixo são propostas. Não devem ser implementadas ou destacadas pela extensão antes de uma decisão explícita do mantenedor.

## 2. Evidências locais já consolidadas

| Componente | Estado local | Evidência | Sintaxe confirmada ou documentada |
|---|---|---|---|
| Texto | Implementado | [text](../../PTML/PTML.Src/components/elements/) | `<text foreground="red" font="bold">Olá</text>` |
| Spinner | Implementado | [Spinner.fs](../../PTML/PTML.Src/components/elements/concretes/Spinner.fs) | `<spinner type="braille" interval="250ms" duration="3s" />` |
| Barra de progresso | Implementado | [Progress.fs](../../PTML/PTML.Src/components/elements/concretes/Progress.fs) | `<progress value="50" max="100" style="blocks" show-value="true" />` |
| Frame | Implementado | [Frame.fs](../../PTML/PTML.Src/components/elements/concretes/Frame.fs) | `<frame framework="photograph" width="10">...</frame>` |
| Árvore de diretórios | Implementado | [DirTree.fs](../../PTML/PTML.Src/components/elements/concretes/DirTree.fs) | `<tree path="./" root-limit="5" />` |
| Lista | Documentado | [brainstorm.md](../utilities/intel/brainstorm.md) | `<list ofstyle="enum">...` |
| Cursor | Documentado parcialmente | [Cursor.fs](../../PTML/PTML.Src/components/elements/abstracts/Cursor.fs) | `<cursor>...</cursor>` |
| Input | Planejado | [brainstorm.md](../utilities/intel/brainstorm.md) | `<input placeholder="Nome" />` |
| Notificação | Planejado | [brainstorm.md](../utilities/intel/brainstorm.md) | `<notification title="..." urgency="high">...</notification>` |
| Toast | Planejado | [brainstorm.md](../utilities/intel/brainstorm.md) | `<toast duration="3s">...</toast>` |
| Carrossel | Planejado | [brainstorm.md](../utilities/intel/brainstorm.md) | `<carousel>...<slide>...</slide></carousel>` |
| Código/Script | Planejado | [Code.fs](../../PTML/PTML.Src/components/elements/abstracts/Code.fs) | `<code src="./script.lua" execute-method="async" defer="true" />` |
| Gráficos | Proposto no brainstorm | [brainstorm.md](../utilities/intel/brainstorm.md) | `<graphs x-coordinates="15"><function>x^2</function></graphs>` |

O estado real deve prevalecer sobre textos planejados: elementos marcados como **IGNORE POR ENQUANTO** não devem ser tratados como suportados.

# 3. Catálogo completo de componentes

## 3.1 Conteúdo, texto e saída

| Componente | Fonte principal | Justificativa para o PTML | Proposta PTML |
|---|---|---|---|
| Texto/label | Rich `Text`; Textual `Label` | Unidade básica já usada pelo PTML; representa texto estático com estilo. | `<text foreground="limegreen" font="bold">Servidor</text>` |
| Fragmento | Brainstorm PTML | Permite divisões menores de texto sem criar layout próprio. | `<frag foreground="red">Erro:</frag><text> arquivo ausente</text>` |
| Texto grande/dígitos | Textual `Digits`; Rich `Text` | Útil em relógios, contadores, placares e dashboards. | `<digits value="03:59" />` |
| Texto rotativo/marquee | CLIs e TUIs | Exibe texto que percorre uma área limitada sem alterar o layout. | `<marquee width="20" direction="left">Deploy em andamento</marquee>` |
| Markdown | Textual `Markdown`; Rich `Markdown` | Documentação, help, changelogs e leitura terminal nativa. | `<markdown src="./README.md" />` |
| Markdown viewer/pager | Textual `MarkdownViewer` | Combina conteúdo longo, índice e navegação em documento. | `<markdown src="./README.md" toc="true" />` |
| Texto destacado | Syntax highlighting em Rich/Textual | Realce de logs, código, JSON e diferenças. | `<highlight language="json" src="./config.json" />` |
| JSON viewer | Rich `JSON`; Textual | Inspecionar objetos estruturados sem imprimir JavaScript/Python. | `<json src="./dados.json" mode="tree" />` |
| XML/YAML viewer | Formatos comuns em CLIs | Inspeção estruturada e legibilidade de configuração. | `<data-format type="yaml" src="./config.yaml" />` |
| Diff viewer | Git, Delta, Difftastic | Comparar versões em interfaces de commit, merge e review. | `<diff src-old="./a.txt" src-new="./b.txt" />` |
| Terminal log | Textual `Log/RichLog`; lipgloss | Saída crescente que acompanha novas linhas sem quebrar o layout. | `<log src="./app.log" follow="true" />` |
| Rich Log/console | Textual `RichLog` | Log com timestamps, cores e objetos renderizáveis. | `<log timestamp="true" level="info">Servidor iniciado</log>` |
| Banner/header | Textual `Header`; CLIs | Identidade estável da aplicação e título da janela. | `<header title="PTML" subtitle="Terminal UI" />` |
| Footer/help bar | Textual `Footer`; Bubble Bubbles `help` | Mostra atalhos relevantes sem ocupar a tela inteira. | `<footer><keybind key="q" action="quit">Sair</keybind></footer>` |
| Status bar | TUIs tradicionais e frameworks modernos | Exibe estado persistente: modo, arquivo, curso, conexões. | `<statusbar><text>Modo: normal</text></statusbar>` |
| Título da janela | OSC 0/2 | Atualiza o contexto do processo no emulador. | `<terminal-title>PTML — compilando</terminal-title>` |
| Badge/tag | Spectre.Console, Lip Gloss, Textual | Estado curto e semântico (`ok`, `warn`, `failed`). | `<badge color="limegreen">OK</badge>` |
| Notificação | OSC 9/99, prompt_toolkit | Alertas externos ao conteúdo principal. | `<notification title="Build" urgency="medium">Concluído</notification>` |
| Toast | Frameworks web/TUI | Feedback temporário que não exige confirmação. | `<toast duration="3s">Arquivo salvo</toast>` |
| Alert/banner | Spectre, Textual | Avisos persistentes com severidade visual. | `<alert severity="error" title="Falha">Servidor indisponível</alert>` |

## 3.2 Estrutura e layout

| Componente | Fonte principal | Justificativa | Proposta PTML |
|---|---|---|---|
| Box/panel | PTML `<box>`, Textual, Terminal.Gui, Spectre | Agrupa conteúdo em borda ou área retangular. | `<box width="40" height="10" title="Resultado">...</box>` |
| Block | PTML | Container visual com título e borda. | `<block title="Status" border="rounded">...</block>` |
| Frame | PTML já implementado | Moldura visual sem assumir todos os containers como bloqueados. | `<frame framework="border" width="50%">...</frame>` |
| Row | PTML | Layout horizontal. | `<row gap="2">...</row>` |
| Column | PTML | Layout vertical. | `<column gap="1">...</column>` |
| Grid | Textual, Terminal.Gui, ncurses | Alinha linhas e colunas com tamanhos mistos. | `<grid columns="12" gap="1">...</grid>` |
| Center | Rich `Align`; CLIs | Centraliza conteúdo em largura ou área disponível. | `<center width="100%">...</center>` |
| Padding/spacer | Prompt_toolkit, Lip Gloss | Controle fino de espaço sem texto visual. | `<spacer size="2" /><text>Conteúdo</text>` |
| Divider/hr | PTML `<hr>` | Separação clara entre seções. | `<hr width="100%" />` |
| Tabs | Textual `TabbedContent`; Terminal.Gui | Divide visualmente trabalhos ou documentos. | `<tabs><tab title="Logs">...</tab><tab title="Config">...</tab></tabs>` |
| Tab strip | Charmbracelet, terminal apps | Navegação horizontal compacta. | `<tabstrip active="logs"><tab id="logs">Logs</tab></tabstrip>` |
| Carousel | PTML já planejado | Alterna telas ou slides. | `<carousel mf-signal="keybind-D" sb-signal="keybind-A"><slide>...</slide></carousel>` |
| Slide | PTML já planejado | Unidade declarativa de carrossel. | `<slide>...</slide>` |
| Split pane | Textual, Terminal.Gui, Tmux | Divide área para visualizações independentes. | `<split direction="horizontal" ratio="40:60"><pane>...</pane><pane>...</pane></split>` |
| Stack/layer | PTML `<layer>` | Sobreposição e posicionamento lógico. | `<layer>...</layer>` |
| Scroll container | Textual `ScrollView`; prompt_toolkit | Define uma área rolável sem exigir scroll manual de todo o terminal. | `<scroll height="12" focus="true">...</scroll>` |
| Viewport | Bubbles `viewport`; pagers | Janela sobre texto ou conteúdo maior. | `<viewport height="20" width="80" src="./documento.txt" />` |
| Modal/dialog | prompt_toolkit, Textual, Terminal.Gui | Interrompe ou foca uma ação específica. | `<dialog title="Confirmar"><text>Salvar?</text><button>Salvar</button></dialog>` |
| Overlay | Bubbles, terminal widgets | Mostra conteúdo sobre a interface atual e restaura depois. | `<overlay mode="modal">...</overlay>` |

## 3.3 Dados tabulares e estruturados

| Componente | Fonte principal | Justificativa | Proposta PTML |
|---|---|---|---|
| Table | Spectre.Console, Textual `DataTable`, Terminal.Gui | Apresentar dados em linhas e colunas com alinhamento. | `<table><thead>...</thead><tbody>...</tbody></table>` |
| Data grid | Terminal.Gui, Textual | Seleção de células, cabeçalhos, edição e navegação. | `<datagrid src="./dados.csv" editable="false" />` |
| Key-value list | CLIs e painéis de status | Parâmetro/valor em diagnóstico e configuração. | `<properties><property name="Versão" value="1.0" /></properties>` |
| Definition list | Manuais terminal | Termo e descrição em duas colunas. | `<definitions><term name="Pager">Navegação por página</term></definitions>` |
| Directory tree | PTML `<tree>`, Textual `DirectoryTree` | Navegação hierárquica de arquivos. | `<tree path="./" root-limit="5" />` |
| Generic tree | Textual `Tree`, Bubbles `tree` | Hierarquias não relacionadas a diretórios. | `<tree-view><node label="Projeto">...</node></tree-view>` |
| File picker | Bubbles `filepicker`, Terminal.Gui | Seleção explícita de arquivos/diretórios. | `<file-picker path="./" mode="open" />` |
| Directory chooser | Ferramentas interativas | Foco exclusivo em diretórios existentes. | `<directory-picker path="./" />` |
| List | PTML já documentado | Ordenação simples com marcadores ou enumeração. | `<list ofstyle="enum"><column><text>...</text></column></list>` |
| List view | Textual `ListView`, Bubbles `list` | Lista selecionável e navegável por teclado. | `<list-view><item value="all">Todos</item></list-view>` |
| Option list | Textual `OptionList` | Opções compactas com estado/foco. | `<option-list><option value="debug">Debug</option></option-list>` |
| Paginator | Bubbles `paginator` | Navegação por página de coleções e listas. | `<paginator page="1" pages="8" />` |

## 3.4 Estado, animação e progresso

| Componente | Fonte principal | Justificativa | Proposta PTML |
|---|---|---|---|
| Spinner | PTML já implementado; Rich, Spectre, cli-spinners | Trabalho indeterminado. | `<spinner type="braille" interval="250ms" duration="-1" />` |
| Status spinner | Rich `status`, Spectre `Status` | Spinner acompanhado de mensagem. | `<status message="Compilando"><spinner /></status>` |
| Progress bar | PTML já implementado | Trabalho determinável em percentual. | `<progress value="50" max="100" show-value="true" />` |
| Multi-progress | Spectre, Textual | Várias operações concorrentes. | `<progress-group><progress label="Build" value="80" /></progress-group>` |
| Task progress | Spectre live display | Nome, conclusão, velocidade e ETA por tarefa. | `<task-progress><task label="Download" value="7" max="10" /></task-progress>` |
| Indeterminate progress | Spinner/barra sem porcentagem | Tarefa sem quantidade conhecida. | `<progress indeterminate="true" />` |
| Meter/gauge | TUIs e dashboards | Valor atual em uma escala fixa. | `<meter value="73" max="100" label="CPU" />` |
| Breakdown chart | Spectre | Comparação proporcional por categorias. | `<chart type="breakdown"><series name="Uso" value="73" /></chart>` |
| Bar chart | Spectre, Textual/Sparkline | Distribuição ou histórico simples. | `<chart type="bar"><series name="CPU" values="40;55;73" /></chart>` |
| Sparkline | Textual `Sparkline` | Série compacta em uma linha. | `<sparkline values="3;5;4;8;6" />` |
| Line chart | TUIs gráficas | Evolução temporal. | `<chart type="line" x="..." y="..."><function>...</function></chart>` |
| Graph/cartesian | PTML já planejado | Coordenadas e funções matemáticas. | `<graphs x-coordinates="15" y-coordinates="30"><function>x^2</function></graphs>` |
| Timer | Bubbles `timer` | Contagem regressiva. | `<timer duration="30s" />` |
| Stopwatch | Bubbles `stopwatch` | Contagem crescente. | `<stopwatch />` |
| Live region | Rich `Live`; Textual | Atualiza um conteúdo sem acumular linhas. | `<live refresh="250ms"><progress value="..." /></live>` |
| Skeleton/loading | Interfaces modernas | Reserva layout enquanto conteúdo é carregado. | `<loading width="30" height="5" />` |
| Health indicator | CLIs de operação | Estado gráfico simples. | `<indicator state="healthy" />` |

## 3.5 Interação e entrada

| Componente | Fonte principal | Justificativa | Proposta PTML |
|---|---|---|---|
| Input | PTML planejado; Textual `Input` | Captura uma linha de texto. | `<input event="single-click" placeholder="Nome" />` |
| Password input | prompt_toolkit `password=True` | Oculta conteúdo sensível. | `<input type="password" placeholder="Senha" />` |
| Text area | Textual `TextArea`; Bubbles `textarea` | Texto multilinha e edição avançada. | `<textarea rows="8" cols="60" />` |
| Masked input | Textual `MaskedInput` | Datas, telefone, IP e padrões. | `<masked-input mask="(999) 999-9999" />` |
| Autocomplete | prompt_toolkit; TUIs modernas | Sugere valores enquanto se digita. | `<autocomplete src="./comandos.txt"><input /></autocomplete>` |
| Prompt text | Spectre.Console, prompt_toolkit | Texto com validação e repetição. | `<prompt label="Nome:" required="true" />` |
| Button | Textual, prompt_toolkit | Ação acionável por teclado e mouse. | `<button action="save" variant="primary">Salvar</button>` |
| Toggle/switch | Textual `Switch`; Terminal.Gui | Ativa/desativa uma opção booleana. | `<switch id="telemetry" value="false" />` |
| Checkbox | Textual, prompt_toolkit | Seleção independente de múltiplas opções. | `<checkbox id="logs" value="true">Logs detalhados</checkbox>` |
| Checkbox list | prompt_toolkit; Textual | Seleção múltipla em uma coleção. | `<checkbox-list><option value="a" selected="true">A</option></checkbox-list>` |
| Radio button | Textual `RadioButton` | Opção única dentro de um conjunto. | `<radio-group><radio value="dev">Dev</radio></radio-group>` |
| Select/dropdown | Textual `Select`; Spectre prompts | Escolha única em espaço compacto. | `<select><option value="pt">Português</option></select>` |
| Option/menu | Terminal menus tradicionais | Navegação por comandos ou ações. | `<menu><menu-item action="open">Abrir</menu-item></menu>` |
| Range/slider | Terminal.Gui e widgets modernos | Seleção numérica em intervalo. | `<slider min="0" max="100" value="40" />` |
| Spinbutton | Terminal.Gui | Incremento/decremento de número. | `<spinbutton min="1" max="10" value="5" />` |
| Date picker | TUIs modernas | Seleção estruturada de datas. | `<date-picker value="2026-11-30" />` |
| Time picker | TUI/framework | Seleção estruturada de horário. | `<time-picker value="14:47" />` |
| Color picker | TUIs gráficas | Escolher paletas ou valores ANSI/truecolor. | `<color-picker mode="rgb" value="#12abef" />` |
| Confirm dialog | prompt_toolkit yes/no; Spectre confirmation | Ação destrutiva ou reversível. | `<confirm title="Excluir?" default="false" />` |
| Message dialog | prompt_toolkit | Informação que exige apenas fechar. | `<dialog type="message" title="Aviso">Operação concluída</dialog>` |
| Form | Textual/Terminal.Gui | Agrupar controles e validação. | `<form><input name="nome" /><button action="submit">Enviar</button></form>` |
| Toolbar | Terminal.Gui; TUIs | Agrupar ações frequentes. | `<toolbar><button>Salvar</button><button>Cancelar</button></toolbar>` |
| Command palette | VS Code, Textual, modern TUIs | Busca rápida de ações por texto. | `<command-palette><command id="save">Salvar</command></command-palette>` |
| Search field | Textual, terminal apps | Filtrar tabelas, listas e documentos. | `<search placeholder="Pesquisar" target="table-1" />` |
| Context menu | Terminal.Gui; TUIs mouse/key | Ações específicas do item focado. | `<context-menu><item action="copy">Copiar</item></context-menu>` |
| Keyboard shortcut | Textual/Bubbles key maps | Associa ações a teclas. | `<keybind key="ctrl+s" action="save" />` |
| Mouse signal | PTML planeja `<signal>` | Clique, switch, passagem do mouse. | `<signal type="button" alt="Salvar" handler="save()" />` |

## 3.6 Navegação, documentos e visualização

| Componente | Fonte principal | Justificativa | Proposta PTML |
|---|---|---|---|
| Pager | Unix `less/more`, Rich pager, TUI `Viewport` | Exibir documentação/logs maiores que a tela com rolagem e busca. | `<pager src="./README.md" mode="alternativo" />` |
| Scrollback viewer | Emuladores e TUIs | Navegar histórico sem perder o shell/estado principal. | `<scrollback source="terminal" />` |
| Breadcrumb | TUIs e navegação hierárquica | Mostrar caminho atual de navegação. | `<breadcrumb><crumb>Projeto</crumb><crumb>src</crumb></breadcrumb>` |
| Table of contents | Textual `MarkdownViewer` | Navegação rápida por títulos de documento. | `<toc target="manual" />` |
| Wizard/stepper | Spectre/CLIs | Fluxos em etapas com botão voltar/avançar. | `<wizard><step title="Destino">...</step></wizard>` |
| Timeline | CLIs de deploy/log | Ordem temporal de eventos. | `<timeline><event time="10:00">Build iniciado</event></timeline>` |
| Calendar | Spectre.Console | Visualização mensal e eventos. | `<calendar month="2026-11"><event day="30">Lançamento</event></calendar>` |
| Accordion/collapsible | Textual `Collapsible` | Esconde detalhes sem remover o conteúdo. | `<collapsible title="Detalhes" open="false">...</collapsible>` |
| Inline link/hyperlink | OSC 8; URL Attribute; PTML `<title>` | Navegação para URL sem sair do layout. | `<title url="https://...">Documentação</title>` |
| Clipboard | OSC 52; PTML `content` | Copiar saída selecionada ou gerada. | `<text content="clipboard">Resultado</text>` |

## 3.7 Integração com terminal

| Componente | Fonte principal | Justificativa | Proposta PTML |
|---|---|---|---|
| Escape sequence | PTML `<escape>` | Emitir sequências declarativas sem ANSI manual. | `<escape sequence="clear-screen" />` |
| Cursor control | PTML `<cursor>` | Mostrar/ocultar ou mover cursor. | `<cursor visible="false" /><cursor x="10" y="5" />` |
| Terminal directive | PTML `<terminal>` | Define modo de resize e buffer. | `<?ptml encoding="UTF-8" terminal-resize="reflow"?>` |
| Bell | BEL/C0; Rich `bell` | Notificar com sinal sonoro opcional. | `<bell />` |
| Mouse tracking | CSI modos privados | Permitir componentes de mouse com fallback a teclado. | `<terminal mouse="sgr">...</terminal>` |
| Alternate screen | CSI `?1049h/l` | Interfaces full-screen e restauração segura do buffer. | `<terminal screen="alternate">...</terminal>` |
| Bracketed paste | CSI `?2004h/l` | Entrada segura em campos de texto. | `<terminal paste="bracketed">...</terminal>` |
| OSC title/link | OSC 2/OSC 8 | Integração sem substituir texto por HTML. | `<terminal-title>Build</terminal-title>` |
| Terminal capability | TERM/COLORTERM/terminfo | Selecionar fallback sem assumir suporte. | `<terminal capabilities="detect" />` |
| Raw input | Unix TTY; terminals | Capturar teclas sem enter. | `<terminal mode="raw" />` |

# 4. Terminal Pager: análise dedicada

## 4.1 Definição

Um terminal pager apresenta conteúdo maior que a viewport atual e permite navegação sem imprimir todas as linhas no fluxo normal do terminal. Implementações clássicas incluem `less` e `more`; em TUIs modernas, um viewport faz o mesmo papel dentro de uma interface.

Fontes:

- Unix `less` e `more` são pagers de linha de comando usados para navegar em saída longa.
- Rich oferece paginação da saída pelo terminal em modo interativo.
- Textual fornece `MarkdownViewer`, `VerticalScroll` e widgets com rolagem.
- Charm Bubble Bubbles fornece `viewport`, `paginator` e `list`.

Links: [pager do Unix less](https://man7.org/linux/man-pages/man1/less.1.html), [Rich Console](https://rich.readthedocs.io/en/stable/console.html), [Textual MarkdownViewer](https://textual.textualize.io/widgets/markdown_viewer/), [Bubbles viewport](https://github.com/charmbracelet/bubbles/tree/main/viewport).

## 4.2 Por que pertence ao PTML

O pager é adequado ao PTML porque combina várias responsabilidades já declaradas pelo projeto:

1. Conteúdo concreto ou documentos em `text`, `markdown`, `log` e `table`.
2. Layout com largura e altura já definidos por containers.
3. Scroll e overflow, que já aparecem na direção de `<row>`, `<column>`, `<frame>` e `<box>`.
4. Modos de terminal alternativo e restauração do estado do cursor.
5. Reflow de conteúdo quando o terminal é redimensionado.

Sem um pager declarativo, o autor precisaria manipular cursor, buffer alternativo, teclas e rolagem manualmente — exatamente o tipo de trabalho que o PTML procura abstrair.

## 4.3 Sintaxe proposta

```ptml
<?ptml encoding="UTF-8" terminal-resize="reflow"?>

<terminal screen="normal">
    <pager
        src="./documentos/guia.txt"
        width="100%"
        height="100%"
        wrap="word"
        line-numbers="true"
        search="true"
        page="1"
    />
</terminal>
```

Exemplo com conteúdo filho:

```ptml
<pager height="20" wrap="word" line-numbers="false">
    <column>
        <text font="bold">Manual do PTML</text>
        <text>Primeira página...</text>
        <text>Segunda página...</text>
    </column>
</pager>
```

Exemplo full-screen:

```ptml
<pager src="./build.log" mode="alternate" follow="true" keybind="q">
    <header title="Build log" />
</pager>
```

## 4.4 Operações mínimas necessárias

- Navegar uma linha: `j`/`k`, seta para baixo/cima.
- Navegar uma página: espaço/Página para baixo, `b/Página para cima`.
- Ir ao início/fim: `g/G`.
- Buscar: `/termo` e `n/N`.
- Recarregar: `r`.
- Sair: `q`, `Esc` ou Ctrl+C.
- Seguir novas linhas em modo `follow=true`.
- Preservar o terminal normal ao sair e restaurar o cursor.
- Desativar navegação interativa em saída não-TTY.
- Respeitar `NO_COLOR`, largura, altura e `terminal-resize`.

## 4.5 Decisões pendentes

Antes de especificar o `<pager>`, o mantenedor precisa decidir:

1. Ele é um elemento concreto ou abstrato?
2. Pode ter filhos PTML ou aceita apenas `src`/texto?
3. Usa buffer alternativo por padrão ou mantém saída no buffer normal?
4. `src` lê arquivo local, URL, stdout capturado ou binding?
5. Qual é o comportamento em pipe, não-TTY e terminal pequeno?
6. Um `q` dentro do pager sai do pager ou da aplicação?
7. Os atalhos são fixos ou configuráveis em `<keybind>`?
8. O pager deve suportar linha por linha, página por página ou ambos?
9. Busca é textual, regex ou ambas?
10. Como o pager se integra a `overflow="clip/wrap/cut/break"`?

## 4.6 Implementação recomendada

Uma implementação inicial poderia separar o componente em quatro partes:

1. **Modelo**: coleção de linhas renderizadas, offset, viewport, modo de busca e estado do follow.
2. **Layout**: calcula linhas visíveis a partir de largura/altura e aplica reflow no resize.
3. **Entrada**: translada teclas para ações sem interpretar ANSI recebido como texto.
4. **Renderização**: redesenha apenas a região da viewport e restaura o terminal ao sair.

O primeiro incremento não deveria usar um pager externo como `less`, porque isso dificultaria o layout PTML, a reflow e a combinação com outros elementos. Um pager deveria usar o mesmo pipeline de layout, buffer e diff já existente no projeto.

# 5. Priorização sugerida

## Alta prioridade

1. `<pager>`: ausência atual, alto uso em logs e documentação.
2. `<table>`: saída estruturada muito comum.
3. `<dialog>` e `<confirm>`: base para decisões interativas.
4. `<button>`, `<select>`, `<radio>` e `<checkbox>`: controles básicos.
5. `<textarea>`: complemento obrigatório de `<input>`.
6. `<statusbar>` e `<header>`: estrutura de aplicação TUI.
7. `<list-view>` e `<option-list>`: navegação de opções.
8. `<scroll>`/`<viewport>`: bloco técnico necessário ao pager e logs.

## Média prioridade

- `<tabs>`, `<tabstrip>`, `<breadcrumb>`.
- `<toast>`, `<alert>` e `<badge>`.
- `<log>`, `<markdown>`, `<highlight>`.
- `<datagrid>`, `<file-picker>`, `<search>`.
- `<sparkline>`, `<chart>`, `<meter>`.
- `<collapsible>`, `<wizard>`, `<calendar>`.

## Baixa prioridade inicial

- `<date-picker>`, `<time-picker>`, `<color-picker>`.
- `<marquee>`, `<digits>`, `<loading>` e `<skeleton>`.
- Gráficos/cartesianos complexos.
- Editor de código completo.
- Integração de scripts/Lua.

# 6. Sintaxe compartilhada recomendada para a próxima etapa

Para manter coerência, novos componentes devem preferir os conceitos já presentes:

- `width` e `height`: inteiros ou porcentagens.
- `overflow`: `break`, `wrap`, `cut`, `clip`.
- `id`: identificação única.
- `snippet`: reutilização de atributos.
- `foreground`, `background`, `font`: estilos já documentados.
- `padding`: atributo já compartilhado por containers.
- `align`: alinhamento existente em elementos como `<frame>`.
- `src`: referência a arquivo, a ser definido por componente.
- `focus`: foco do componente interativo.
- `disabled`: desativação sem remoção do elemento.
- `hidden`: existência sem renderização.

Essas sugestões não alteram a especificação atual. Cada atributo precisa ser testado, validado e aprovado antes de virar API oficial.

# 7. Critérios de aceite para novos componentes

1. A entrada é válida em PTML sem depender de ANSI manual.
2. A saída respeita `width`, `height`, overflow e resize.
3. Funciona em TTY e não-TTY com fallback definido.
4. Suporta Unicode e largura visual sem quebrar a margem.
5. Restaura cursor, buffer alternativo e estado do terminal.
6. Tem teste unitário de layout e teste de renderização.
7. Tem exemplo mínimo no diretório de testes.
8. Documenta estado implementado, planejado ou experimental.
9. Não captura o sistema inteiro se o componente precisar apenas de uma tecla.
10. Não adiciona dependência externa sem necessidade demonstrada.

# 8. Fontes de referência

## Fontes locais

- [README.md](../../README.md)
- [brainstorm.md](../utilities/intel/brainstorm.md)
- [copilot-instructions.md](../../.github/copilot-instructions.md)
- [SKILL.md](../../.github/SKILL.md)
- [Progress.fs](../../PTML/PTML.Src/components/elements/concretes/Progress.fs)
- [Spinner.fs](../../PTML/PTML.Src/components/elements/concretes/Spinner.fs)
- [Frame.fs](../../PTML/PTML.Src/components/elements/concretes/Frame.fs)
- [DirTree.fs](../../PTML/PTML.Src/components/elements/concretes/DirTree.fs)

## Documentação externa consultada

- [Textual Widget Gallery](https://textual.textualize.io/widget_gallery/)
- [Textual MarkdownViewer](https://textual.textualize.io/widgets/markdown_viewer/)
- [Textual SelectionList](https://textual.textualize.io/widgets/selection_list/)
- [Spectre.Console](https://spectreconsole.net/)
- [Spectre.Console widgets and prompts](https://spectreconsole.net/console/)
- [Bubble Tea](https://github.com/charmbracelet/bubbletea)
- [Charm Bubbles](https://github.com/charmbracelet/bubbles)
- [Bubbles Paginator](https://github.com/charmbracelet/bubbles/tree/main/paginator)
- [Bubbles Viewport](https://github.com/charmbracelet/bubbles/tree/main/viewport)
- [Bubbles File Picker](https://github.com/charmbracelet/bubbles/tree/main/filepicker)
- [prompt_toolkit Dialogs](https://python-prompt-toolkit.readthedocs.io/en/master/pages/dialogs.html)
- [Rich Console API](https://rich.readthedocs.io/en/stable/console.html)
- [Rich Console Reference](https://rich.readthedocs.io/en/stable/reference/console.html)
- [Terminal.Gui](https://github.com/gui-cs/Terminal.Gui)
- [NCURSES: Programming With Curses](https://invisible-island.net/ncurses/ncurses-intro.html)
- [Unix `less` manual](https://man7.org/linux/man-pages/man1/less.1.html)
- [cli-spinners](https://github.com/sindresorhus/cli-spinners)
- [gosuri/uitable](https://github.com/gosuri/uitable)

# 9. Resumo executivo

Os componentes mais relevantes para o PTML podem ser divididos em cinco famílias:

1. **Exibição**: texto, markdown, tabelas, árvores, logs, JSON, gráficos.
2. **Controle**: input, textarea, botões, checkbox, radio, select e formulário.
3. **Estado**: spinner, status, progress, timer, meter e live display.
4. **Navegação**: pager, viewport, tabs, list view, paginator e tree.
5. **Integração**: cursor, mouse, OSC, buffer alternativo, clipboard e notificações.

Desses, o `<pager>` é o componente novo recomendado como primeiro item da etapa seguinte. Ele amplia uma lacuna real do PTML e pode reutilizar os sistemas de tamanho, overflow, terminal, cursor e renderização já presentes na arquitetura.
