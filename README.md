# PTML

**PTML (Portable Terminal Markup Language)** é uma linguagem de marcação declarativa para construir interfaces de terminal estruturadas, legíveis e expressivas.

A proposta é trazer para o terminal uma experiência conceitualmente semelhante ao que HTML e CSS oferecem para interfaces gráficas web, com uma sintaxe baseada em XML para descrever layouts, componentes, estilos e relacionamentos. O PTML busca reduzir tarefas como:

- Manipulação manual de ANSI Escape Codes.
- Posicionamento de conteúdo caractere por caractere.
- Gerenciamento procedural de layouts.
- Manutenção de código visual difícil de reutilizar.

A descrição anterior também menciona animações, com a ressalva de que elas ainda não funcionam corretamente.

Em vez de escrever:

```fs
printf "\u001b[31mHello World\u001b[0m"
```

Você pode descrever o conteúdo com PTML:

```ptml
<text foreground="red">
    Hello World
</text>
```

## Índice

- [Instalação](#instalação)
- [Primeiros passos](#primeiros-passos)
- [Principais recursos](#principais-recursos)
- [Conceitos fundamentais](#conceitos-fundamentais)
- [Exemplo completo](#exemplo-completo)
- [Estado atual](#estado-atual)
- [Documentação do site](#documentação-do-site)
- [Filosofia](#filosofia)

## Instalação

### Executável

1. Clone o repositório:

   ```sh
   git clone "https://github.com/rafael-serafin1/ptml.git"
   ```

2. Gere o executável e adicione-o ao `PATH`:

   ```sh
   python build.py
   ```

   Como alternativa, use os scripts disponíveis em `shell/`:

   ```sh
   cd ./shell
   .\build.ps1
   .\build.sh
   ```

3. Verifique a instalação:

   ```sh
   ptml --version
   ```

### Extensão para Visual Studio Code (em desenvolvimento)

1. Empacote a extensão:

   ```sh
   python package.py "pack"
   ```

   Como alternativa, use os scripts disponíveis em `shell/`:

   ```sh
   cd ./shell
   .\package.ps1 "pack"
   .\package.sh "pack"
   ```

2. Na pasta `syntax-highlighter`, localize o arquivo `.vsix`, clique nele com o botão direito e selecione **Install Extension VSIX**.

## Primeiros passos

Comece com os elementos básicos antes de explorar os demais componentes.

### Texto

```ptml
<text>Hello World</text>
```

### Layout vertical

```ptml
<column>
    <text>Item 1</text>
    <text>Item 2</text>
</column>
```

### Layout horizontal

```ptml
<row gap="1">
    <text>A</text>
    <text>B</text>
</row>
```

Resultado:

```text
A B
```

### Containers

```ptml
<box>
    <text>Hello World</text>
</box>
```

### Blocos nomeados

```ptml
<block title="Informações">
    <text>CPU: 73%</text>
</block>
```

## Principais recursos

### Layouts

Os elementos de layout organizam o conteúdo:

- `<row>` — distribuição horizontal.
- `<column>` — distribuição vertical.
- `<layer>` — organização em profundidade (camadas).
- `<cell>` — grids e divisões.

### Componentes visuais

Os elementos visuais documentados incluem:

- `<text>`
- `<frag>`
- `<box>`
- `<block>`
- `<hr>`
- `<spinner>`

Exemplo de bloco:

```ptml
<block title="Status">
    <text>Servidor Online</text>
</block>
```

Resultado:

```text
┌─Status──────────┐
│ Servidor Online │
└─────────────────┘
```

### Estilização

Os recursos de estilo descritos incluem cores, backgrounds, fontes ANSI, negrito, itálico, sublinhado, blink e tachado (*strike-through*).

```ptml
<text foreground="limegreen" font="bold">
    Sistema Operacional
</text>
```

### Componentização

O elemento `<snippet>` é apresentado como uma forma de reutilizar estilos:

```ptml
<snippet id="warning">
    foreground="red"
    font="bold"
</snippet>

<text snippet="warning">
    Erro crítico
</text>
```

### Elementos interativos

O projeto prevê suporte para os elementos:

```ptml
<input  />
<signal />
<code   />
```

Esses elementos estão associados à proposta de interfaces interativas e integração com scripts F#.

## Conceitos fundamentais

Os elementos PTML são apresentados em duas categorias:

### Elementos concretos

Renderizam conteúdo no terminal. 

Exemplos:
```ptml
<text>
<box>
<block>
<spinner>
<hr>
```

### Elementos abstratos

Controlam o layout e o fluxo sem necessariamente renderizar conteúdo por conta própria. 

Exemplos:
```ptml
<row>
<column>
<layer>
<cell>
<terminal>
```

## Exemplo completo

```ptml
<?ptml encoding="UTF-8" terminal-resize="reflow"?>

<terminal x-align="center">
    <block title="Sistema" border="rounded">
        <column>
            <text foreground="limegreen">
                Servidor Online
            </text>
            <hr />
            <row gap="2">
                <text>CPU: 73%</text>
                <text>RAM: 41%</text>
            </row>
        </column>
    </block>
</terminal>
```

## Estado atual

O status abaixo mantém as categorias e os itens registrados no README anterior. As reticências nas categorias de falhas não especificavam elementos.

- **Funcionando:** Frames, DirTrees, Listas, Macro de Caracteres Especiais e Títulos Básicos.
- **Funcionando de forma errada:** ...
- **Não funcionando:** ...
- **Em construção:** Títulos Sombreados.
- **Planejados:** Notificações, Inputs avançados, Graphs, Output binding e execução integrada de código.

## Documentação do site

Uma versão navegável da documentação está disponível em [`docs-site/`](docs-site/). Para executá-la localmente:

```sh
cd docs-site
npm install
npm run dev
```

Para gerar os arquivos estáticos:

```sh
npm run build
```

O site organiza a documentação em páginas com URLs próprias e cobre os elementos cujo comportamento está confirmado no parser e no renderizador.

## Filosofia

O PTML não tenta substituir linguagens de programação. Seu objetivo é ser uma **camada declarativa** para construir interfaces de terminal, tornando layouts complexos mais legíveis, reutilizáveis e fáceis de manter.
