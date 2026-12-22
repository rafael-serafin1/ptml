<a id="readme-top"></a>

<div align="center">
  <a href="https://github.com/rafael-serafin1/ptml">
    <img src="assets/ptml.svg" alt="Logo do PTML" width="160" height="160">
  </a>

  <h1 align="center">PTML</h1>

  <p align="center">
    <strong>Portable Terminal Markup Language</strong>
    <br />
    Uma linguagem declarativa para criar interfaces de terminal com sintaxe semelhante a XML.
    <br />
    <br />
    <a href="#primeiros-passos"><strong>Começar agora »</strong></a>
    &middot;
    <a href="docs-site/">Documentação</a>
    &middot;
    <a href="https://github.com/rafael-serafin1/ptml/issues">Reportar problema</a>
  </p>

  <p align="center">
    <a href="https://github.com/rafael-serafin1/ptml/stargazers">
      <img src="https://img.shields.io/github/stars/rafael-serafin1/ptml.svg?style=for-the-badge" alt="Stars">
    </a>
    <a href="https://github.com/rafael-serafin1/ptml/network/members">
      <img src="https://img.shields.io/github/forks/rafael-serafin1/ptml.svg?style=for-the-badge" alt="Forks">
    </a>
    <a href="https://github.com/rafael-serafin1/ptml/issues">
      <img src="https://img.shields.io/github/issues/rafael-serafin1/ptml.svg?style=for-the-badge" alt="Issues">
    </a>
    <a href="extension/LICENSE">
      <img src="https://img.shields.io/badge/licença-MIT-blue.svg?style=for-the-badge" alt="License MIT">
    </a>
  </p>
</div>

<details>
  <summary><strong>Sumário</strong></summary>

  - [Sobre o projeto](#sobre-o-projeto)
  - [Construído com](#construído-com)
  - [Primeiros passos](#primeiros-passos)
  - [Como usar](#como-usar)
  - [Pontos da linguagem](#pontos-da-linguagem)
  - [Exemplo completo](#exemplo-completo)
  - [Estado atual e limitações](#estado-atual-e-limitações)
  - [Visão futura](#visão-futura)
  - [Documentação do site](#documentação-do-site)
  - [Contribuindo](#contribuindo)
  - [Licença](#licença)
  - [Contato](#contato)
  - [Agradecimentos](#agradecimentos)
</details>

---

## Sobre o projeto

**PTML (Portable Terminal Markup Language)** é uma linguagem de marcação declarativa para construir interfaces de terminal estruturadas, legíveis e expressivas.

A proposta é levar para o terminal uma experiência conceitualmente semelhante à combinação de **HTML + CSS** para interfaces gráficas, mas com uma sintaxe baseada em XML voltada ao texto e ao cursor.

Em vez de montar manualmente sequências ANSI:

```fs
printf "\u001b[31mHello World\u001b[0m"
```

Você pode declarar o conteúdo:

```ptml
<text foreground="red">
    Hello World
</text>
```

O PTML procura abstrair tarefas como:

- Manipulação manual de códigos ANSI.
- Posicionamento caractere por caractere.
- Gerenciamento procedural de layouts.
- Reutilização de estruturas visuais.
- Construção de interfaces com componentes e estilos declarativos.

> O PTML é uma camada declarativa para interfaces de terminal. Ele não tenta substituir linguagens de programação; F# e C# continuam responsáveis pela integração e pela implementação do runtime.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Construído com

- [F#](https://fsharp.org/) — parser, árvore, layout e renderização.
- [C#](https://learn.microsoft.com/dotnet/csharp/) — componentes auxiliares do runtime.
- [.NET 10](https://dotnet.microsoft.com/) — plataforma alvo dos projetos.
- [MoonSharp](https://www.moonsharp.org/) — execução de Lua dentro do PTML.
- [Python](https://www.python.org/) — scripts auxiliares de build e empacotamento.
- [VS Code](https://code.visualstudio.com/) — extensão de linguagem em desenvolvimento.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Primeiros passos

### Pré-requisitos

- .NET SDK 10.
- Python 3, para os scripts auxiliares.
- Node.js/npm, somente para a extensão VS Code ou para o site de documentação.

### Executar o projeto diretamente

Na raiz do repositório:

```sh
dotnet restore PTML/PTML.Src/PTML.Src.fsproj
dotnet build PTML/PTML.Src/PTML.Src.fsproj
dotnet run --project PTML/PTML.Src/PTML.Src.fsproj -- run index.ptml
```

Para consultar os comandos disponíveis:

```sh
dotnet run --project PTML/PTML.Src/PTML.Src.fsproj -- --help
```

### Build publicado

O `Makefile` oferece uma publicação para o sistema operacional atual:

```sh
make all
```

O executável publicado é colocado em `build/`.

> O `build.py` continua disponível como automação multiplataforma, mas hoje ele espera uma pasta `src/` que não corresponde ao layout atual (`PTML/PTML.Src/`). Para o estado atual do repositório, prefira os comandos `dotnet` acima.

### Extensão para VS Code

A extensão está em `extension/` e ainda está em desenvolvimento.

```sh
python package.py pack
```

Esse comando compila e gera o arquivo `.vsix` dentro de `extension/`. É necessário ter `npm` e o comando `vsce` disponíveis.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Como usar

### 1. Crie um arquivo `.ptml`

```ptml
<terminal x-align="start">
    <text foreground="limegreen" font="bold">
        Hello, PTML!
    </text>
</terminal>
```

### 2. Execute

Com o executável instalado no `PATH`:

```sh
ptml run exemplo.ptml
```

Ou diretamente pelo projeto:

```sh
dotnet run --project PTML/PTML.Src/PTML.Src.fsproj -- run exemplo.ptml
```

### 3. Use os modos disponíveis

```sh
ptml run exemplo.ptml
ptml watch exemplo.ptml
ptml debug exemplo.ptml
```

- `run` renderiza o arquivo.
- `watch` observa alterações e atualiza o terminal.
- `debug` mostra etapas internas do pipeline.
- `--window` força a execução em uma janela do sistema no Windows.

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

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Pontos da linguagem

### Elementos concretos

Renderizam conteúdo visual no terminal:

- `<text>` e `<frag>`
- `<box>` e `<block>`
- `<hr>`
- `<spinner>` e `<progress>`
- `<frame>`
- `<tiny>` e `<title>`
- `<tree>`
- `<char>`

### Elementos abstratos

Controlam o layout ou o fluxo:

- `<row>`
- `<column>`
- `<layer>`
- `<cell>`
- `<terminal>`
- `<cursor>`  
- `<list>`
- `<notification>`

### Estilização

O PTML suporta estilos declarativos, incluindo cores de foreground/background, fontes ANSI, negrito, itálico, sublinhado, blink e tachado.

```ptml
<text foreground="limegreen" font="bold">
    Sistema Operacional
</text>
```

Os nomes de cores, combinações de fontes e regras de precedência devem ser consultados no parser e na documentação do site antes de serem usados.

### Componentização com snippets

```ptml
<snippet id="warning">
    foreground="red"
    font="bold"
</snippet>

<text snippet="warning">
    Erro crítico
</text>
```

### Scripts Lua com `<code>`

O elemento `<code>` executa Lua através do MoonSharp. Um script pode localizar um elemento pelo `id` e alterar seu texto:

```ptml
<text id="output">null</text>

<code execute-method="seq" defer="true">
    local output = PTML.FindById("output")
    output.value = "Hello, World!"
</code>
```

Também é possível carregar um arquivo externo:

```ptml
<code
    src="./script.lua"
    execute-method="async"
    defer="true"
/>
```

No estado atual:

- `execute-method` aceita `seq` e `async`.
- `async` é aceito, mas executa de forma síncrona.
- `defer="false"` executa durante a construção do DOM.
- `defer="true"` executa antes da construção da árvore semântica.
- `src` deve apontar para um arquivo `.lua`.
- O caminho de `src` é resolvido em relação ao arquivo `.ptml`.
- O script pode usar `PTML.FindById()` ou `PTML.getElementById()`.
- A API atual permite diversas interações diferentes com o DOM, alguns exemplos:
 + Buscar elementos por `id` e `nome` da tag.
 + Obter o parente de um elemento.
 + Obter os elementos-filhos de um elemento.
 + Atribuir um atributo para um elemento.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Exemplo completo

```ptml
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

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Estado atual e limitações

### Implementado no fluxo atual

- Parser e construção da árvore DOM.
- Layout horizontal, vertical e em camadas.
- Texto, fragmentos, caixas, blocos, linhas e componentes visuais.
- Listas, títulos, textos pequenos e macros de caracteres especiais.
- Spinners, progresso, frames e notificações.
- Execução básica de Lua via MoonSharp.
- Mutação do texto de elementos por `id`.
- Watch e debug do pipeline.
- Extensão VS Code em desenvolvimento.

### Limitações conhecidas

- `execute-method="async"` não cria execução em segundo plano; o valor é aceito, mas o script continua síncrono.
- A API Lua atual não cria nem remove elementos e não altera atributos ou estrutura do DOM.
- Scripts externos precisam usar `.lua`; o host abre o arquivo, não o Lua.
- O sandbox rígido do MoonSharp restringe módulos de sistema e arquivos.
- O elemento `<layer>` possui comportamento conhecido como incorreto.
- A compatibilidade visual pode variar entre terminais, especialmente em Unicode, largura de caracteres e dimensões.
- O `build.py` aponta para um caminho de projeto desatualizado.
- O repositório ainda não possui uma suíte ampla de testes automatizados para todos os componentes.

### Em construção ou planejado

- Inputs avançados e eventos interativos.
- Execução Lua realmente assíncrona.
- Atualização de atributos e estrutura do DOM.
- Estado compartilhado e output binding.
- Graphs e árvores visuais.
- Melhor isolamento, limites de execução e mensagens de erro para scripts.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Visão futura

A direção do PTML é permitir aplicações de terminal mais dinâmicas sem transformar os scripts em responsáveis pelo desenho do terminal.

O modelo pretendido é:

```text
script Lua -> API pequena do PTML -> estado do documento -> renderizador -> terminal
```

Assim, o script descreve **o que mudou**, enquanto o runtime PTML continua responsável por **como renderizar**.

Os próximos passos naturais são:

- Eventos e handlers para elementos interativos.
- Atualizações assíncronas com fila segura.
- Estado compartilhado entre scripts e elementos.
- Mutação controlada da estrutura do DOM.
- Mais validação de segurança e limites de recursos.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Documentação do site

Uma versão navegável da documentação está disponível em [`docs-site/`](docs-site/).

```sh
cd docs-site
npm install
npm run dev
```

Para gerar os arquivos estáticos:

```sh
npm run build
```

O site organiza a documentação em páginas próprias e cobre os elementos confirmados no parser e no renderizador.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Contribuindo

Contribuições são bem-vindas.

1. Faça um fork do projeto.
2. Crie uma branch:

   ```sh
   git checkout -b feature/minha-feature
   ```

3. Faça alterações pequenas e focadas.
4. Valide o projeto:

   ```sh
   dotnet build PTML/PTML.Src/PTML.Src.fsproj
   ```

5. Envie um pull request.

Ao propor uma nova tag, atributo ou semântica do PTML, confirme a especificação no código, nos testes e na documentação antes de implementar.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Licença

A extensão declara licença MIT. Consulte [`extension/LICENSE`](extension/LICENSE) para os termos completos.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Contato

Rafael Serafin — [@rafael-serafin1](https://github.com/rafael-serafin1)

Projeto: [https://github.com/rafael-serafin1/ptml](https://github.com/rafael-serafin1/ptml)

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>

## Agradecimentos

- [Best-README-Template](https://github.com/othneildrew/Best-README-Template), pela estrutura base.
- [MoonSharp](https://www.moonsharp.org/), pelo runtime Lua embarcado.
- Comunidade .NET/F#, pelas ferramentas usadas no projeto.

<p align="right">(<a href="#readme-top">voltar ao topo</a>)</p>
