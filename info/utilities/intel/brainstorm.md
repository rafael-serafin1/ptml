## Procedural Instruction

`<?ptml encoding="UTF-8" terminal-resize="reflow" console-instance="default"?>` <br />
Serve como Instrução Procedural, além de garantir que ao terminal resize o retained-mode rendering vai ser corretamente aplicado. <br />
Valores possíveis para atributo ***terminal-resize***:  
```
reflow              (valor padrão)
clip
static
```
Valores possível para atributo ***console-instance***:
```
default             (valor padrão)
clear               (limpa o terminal antes de mostrar o conteúdo)
wait                
    (independente do tipo de execução, o console vai esperar por uma keybind a ser apertada:
        Enter     -> finaliza com sucesso, sem apagar o conteúdo
        Backspace -> finaliza, apagando o conteúdo
        Tab       -> re-renderiza o conteúdo 
    )
```

>> Elementos com título `IGNORE POR ENQUANTO` significa que sua lógica ainda estão sendo desenvolvida corretamente.

---
## Elemento Comentário `<!-- -->`
São ignorados pelo parser. Servem para comentar código.

---
## Categorização de Elementos PTML
Os elementos PTML são categorizados em dois tipos, concreto e abstrato. Elementos concretos são aqueles que desenham/escrevem alguma no terminal. Já os elementos abstratos são aqueles que não desenham, mas definem o fluxo e direção do conteúdo de forma expressiva.

Sendo assim, atualmente os concretos são:
```ptml
<frag>
<text>
<box>
<block>
<hr>
<spinner>
<progress>
<frame>
<tree>
<char>
<tiny>
<title>
---> Em desenvolvimento
<signal>
<input>
<entity>
<bind>
<graphs>
```

Agora, os abstratos são:
```ptml
<row>
<column>
<layer>
<terminal>
<cell>
<snippet>
<escape>
<cursor>
<list>
<notification>
<code>
---> Em desenvolvimento
<toast>
<nav>
<carousel>  
<slide>
<function>
```

---
## Atributos Globais
São aqueles que qualquer elemento tem disponível para usar. Sendo eles:

***id***:
Atributo que aplica um identificador único ao elemento.

***snippet***:
*LEIA `<snippet>` PARA MELHOR CONTEXTO* 
Atributo que todos os elementos possuem e que faz a adição dos atributos resumidos no elemento `<snippet>`.
> OBS.1: Se o `<snippet>` tiver atributos que o elemento não possui, exemplo `padding` para `<text>`, a execução não será interrompida, mas um aviso será gerado no terminal para deixar claro que aquele atributo não existe para tal elemento.

***content***:
Atributo que faz referência ao conteúdo do elemento. Valores possíveis:
O conteúdo copiado corresponde à saída visual do elemento renderizado isoladamente, incluindo bordas, separadores e espaços de layout.
```
clipboard       =>      Copia o texto para a área de transferência Crtl-C Crtl-V
primary         =>      Copia o conteúdo selecionado e envia para a área de transferência primária
secondary       =>      Copia o conteúdo selecionado e envia para a área de transferência secundária
```
1. Exemplo :
  + Input
  ```ptml
    <text content="clipboard">Olá mundo!</text>
  ```
  + Output
  ```cmd
    Olá mundo!          (Olá mundo foi copiado para a área de transferência, sem impedir que ele também fosse mostrado na tela)
  ```

--- 
## Atributos Compartilhados

Aqui é citado atributos que são compartilhados por mais de 2 elementos simultaneamente e que possuem lógica de funcionamento igual.

### Atributo ***width/height***:
Compartilhado entre os elementos
```
<box>
<block>
<hr>
<bind>
<progress>
<frame>
```

Corresponde a largura e altura do componente. Seus valores são numéricos inteiros ou específicos. Em caso de não declaração, o valor padrão é `auto` (renderiza no tamanho necessário para confortar o texto). Valores não-numéricos específicos:
```
auto                                    (renderiza do tamanho necessário)
Nº%                                     (valor associado ao elemento-pai substituindo Nº por número --> percentage. Exemplo: 40%)
```

Em caso de não possuir um elemento-pai, a porcentagem será tirada do tamanho total do terminal.
Exemplo:
- Input
```ptml
<?ptml enconding="UTF-8" terminal-resize="reflow"?>
<box width="50%" height="50%"></box>                 <!-- ocupa 50% do tamanho total do terminal, já que não possui elemento-pai -->
```

### Atributo ***overflow***:
Compartilhado entre os elementos
```
<row>
<column>
<layer>             (antigo <depth>)
<box>
<block>
<input>
<frame>
```

Atributo que define o comportamento do container em caso de overflow de conteúdo. Caso não seja explicitado o resoluto em caso de overflow, o valor por padrão é o `break` (quebra o conteudo em uma nova linha). Valores possíveis:
```                                 
break                               (quebra em qualquer caractere)
wrap                                (quebra respeitando palavras)
cut                                 (corta texto bruto) 
clip                                (recorta área renderizada final)
```

Caso de containeres compostos<br />
Exemplo:
- Input
```ptml
<row overflow="wrap">
    <box width="20"/>
    <box width="20"/>
</row>
```

> Obs: O uso do `overflow` é diretamente ligado ao `width/height`. Casos:
```
se `width` = 'auto' e `height` != 'auto' --> overflow vai ser considerado apenas para o `height`
se `width` != 'auto' e `height` = 'auto' --> overflow vai ser considerado apenas para o `width`
se `width` = 'auto' e `height` = 'auto' --> overflow vai ser considerado apenas para ambos
se `width` != 'auto' e `height` != 'auto' --> overflow é totalmente desconsiderado
```

### Atributo ***padding***:
Atributo que define o espaço entre a borda e o conteúdo, sendo seu valor padrão 0. Compartilhado entre os elementos
```
<box>
<block>
<frame>
```

- Input 
```ptml
<box padding="1">
    <text>Olá</text>
</box>
```

- Output
```cmd
┌─────┐
│     │
│ Olá │
│     │
└─────┘
```

> Como é possível ver, a distância do conteúdo para as bordas verticais e horizontais são de 1 assim como foi referenciado no atributo padding.
> No entanto, é possível definir o padding vertical e horizontal através de valores separados por 'x'. O número que antecede o caractere define o padding vertical, enquanto que o número que precede o caractere 'x' define o padding horizontal. 

Exemplo:
- Input
```ptml
<box padding="1x0">
    <text>Olá</text>
</box>
```

- Output
```cmd
┌───┐
│   │
│Olá│
│   │
└───┘
```

> Em caso de ter um valor negativo para o padding, um erro vai aparecer na tela e a execução será forçada a parar.

### OBS:
Textos crus existem, mas eles não causam inutilização do elemento `<text>` pelo fato de eles não possuírem outra forma de serem estilizados, mas no fim eles acabam virando nó padrão de `<text>`.

### Atributo ***url***:
Atributo responsável por aderir uma url de um site ao texto. Compartilhado entre os elementos:
```
<text>
<frag>
<tiny>
```

Seu uso é simples:

- Input
```ptml
<text url="https://github.com/rafael-serafin1">Github</text>
```

- Output
```
Github  
```

---
## Atributos Multivalorados
São atributos que podem ter um ou mais valores simultaneamente, sendo esses divididos por ';'. 

> Para se definir se um atributo pode ser multivalorado ou não, basta olhar para cada valor do atributo, se o valor for independente, ou seja, se for um valor que não depende de pattern-matching, então é um atributo multivalorado.

Exemplo:
`font="italic;bold"`

Os atributos que suportam mais de um valor ao mesmo tempo são:
```
font                        (atributo que define a estilização de fonte do texto, implementado)   
sequence                    (<escape>, atributo multivalorado implementado)
```

---
## Navegação de Elementos Interativos

### Navegação de Conjuntos

É possível navegar por conjuntos de itens interagíveis através das `arrow-right` e `arrow-left`. O que representa um conjunto é um bloco semântico (sempre `<block>`) nomeado que permite interagir com elementos interativos como `<signal>` e `<input>`, sem houver conflito com outros elementos interativos.

Exemplo:
- Input
```ptml
<row gap="1">
    <block title="Gênero">
        <list>
            <signal type="radio" alt="Masculino"/>
            <signal type="radio" alt="Feminino" />
            <signal type="radio" alt="Outro"    />
        </list>
    </block>

    <block title="Todo">
        <column>
            <signal type="switch" alt="Bake a cake"     />
            <signal type="switch" alt="Study for exam"  />
            <signal type="switch" alt="Go to shopping"  />
        </column>
    </block>
</row>
```

- Output
```cmd
┌──Gênero*──┐ ┌──Todo──────────┐
│● Masculino│ │□ Bake a cake   │ 
│○ Feminino │ │□ Study for exam│
│○ Outro    │ │□ Go to shopping│
└───────────┘ └────────────────┘
```

> Navegação começa mirando no primeiro bloco nomeado conhecido, ou seja, no `Gênero`.
> Para que o usuário entenda qual bloco nomeado está apontando, um '*' deve ser gerado ao lado do título, por questões de `UX`.
> Assim que apontando, o navegador de conjuntos disponibiliza a navegação na lista de `<signal type="radio" />` via `arrow-up` e `arrow-down`.
> Quando o usuário apertar `arrow-right`, o esperado é que o estado atualize e quem passa a ser apontado seja o `Todo`, disponibilizando para que a navegação entre a lista de `<signal type="switch">` (mais conhecido como `checkbox`).
> Ao pressionar `arrow-up` ou `arrow-down`, é possível alternar entre os elementos interativos do conjunto. Nesse caso, o elemento-alvo passaria a ser o `<signal alt="Feminino" />`. Pressionando `enter`, você altera o estado do elemento, o que nesse caso seria escolher a nova opção, além de também servir como gatilho para uma função que esteja declarada no atributo `handler`. Caso não haja nenhuma função apontada, então ele só altera o estado interno de `Checked`.

*aperta `arrow-right`*

- Output
```cmd
┌──Gênero───┐ ┌──Todo*─────────┐
│● Masculino│ │□ Bake a cake   │ 
│○ Feminino │ │□ Study for exam│
│○ Outro    │ │□ Go to shopping│
└───────────┘ └────────────────┘
```

> **A navegação só funciona com blocos semânticos nomeados e, na ausência deles, ocorrerá conflito de handling**

Uma navegação de conjuntos está implementada em `PTML/PTML.Complexs/playground`, use `dotnet run` para experimentar. Aqui vai uma foto de como ficou:<br />
![Navigation](../../../assets/navigation.png)

O conjunto que estiver em mira é aquele cuja opção atual está com background darkgreen, já as outras estão com foreground darkgreen.

### Navegação em Subconjuntos

Quando há mais de um bloco nomeado, com mais de um elemento interativo dentro, o comportamento esperado é que ao clicar `arrow-left/right`, a seleção passe por todos os elementos interativos do primeiro bloco nomeado e, no próximo clique, o alvo seja o próximo bloco nomeado, começando no primeiro elemento interativo declarado dentro dele.

Exemplo:
- Input
```ptml
<row gap="1">
    <block title="">
        <column>
            <input placeholder="Nome:" max="65" />
            <list>
                <signal type="radio" alt="Masculino"/>
                <signal type="radio" alt="Feminino" />
                <signal type="radio" alt="Outro"    />
            </list>
        </column>
    </block>

    <block title="Todo">
        <column>
            <signal type="switch" alt="Bake a cake"     />
            <signal type="switch" alt="Study for exam"  />
            <signal type="switch" alt="Go to shopping"  />
        </column>
    </block>
</row>
```

---
### Elemento `<text>`

`<text></text>`
Faz o display de seu conteúdo no terminal com estilização. 

Exemplo:
- Input
```ptml
<text>Hello World!</text>
```

- Output
```terminal
Hello World!
```
 
Através do atributo `foreground=` e `background=`, pode-se escolher valores pré-determinados para a cor final do texto.

Exemplo:
- Input
```ptml
<text foreground="red">Este texto está vermelho!</text>
<text background="cyan">O fundo desse texto está na cor ciano.</text>
<text foreground="black" background="white">Ambos foreground e background estão coloridos nesse.</text>
```

- Output
```terminal
Este texto está vermelho!
O fundo desse texto está na cor ciano.
Ambos foreground e background estão coloridos nesse.
```

#### *Valores possíveis para o atributo `foreground` (o mesmo vale para `background`, ambas tem suporte a cores hexadecimais):*
```
none -- [0m
black -- [30m
red -- [31m
green -- [32m
gold -- [33m
blue -- [34m
purple -- [35m
cyan -- [36m
fire -- [1;31m
limegreen -- [1;32m
yellow -- [1;33m
lightblue -- [1;34m
lilac -- [1;35m
crystal -- [1;36m
gray -- [1;30m
lightgray -- [1;37m
```
**tenha em mente que essa tabela pode sofrer alterações e que são as cores esperadas para o renderer**

#### *O atributo `font` faz a estilização da fonte através de valores possíveis descritos abaixo:*
```
reset
bold
dim
italic
underline
slow-blink
rapid-blink
reverse                 (marked)
conceal                 (hidden)
strike-through
overline
double-underline
```

### OBS:
Caracteres Unicode complexos como emojis por enquanto serão ignorados e apenas seu código será colocado na tela.

---
## Elemento `<frag>`

`<frag></frag>`
Elemento que representa um fragmento de um texto (`<text>`). Sua função é estilizar partes específicas do texto para vários mótivos como ênfase e destaque.

### BUGADO PRA CARALHO!

Exemplo:
- Before
```ptml
<row>
    <text>Príons são </text>
    <text foreground="gray" font="bold">proteínas infecciosas</text>
    <text>.</text>
</row>
```

- After
```ptml
<text>Príons são <frag foreground="gray" font="bold">proteínas infecciosas</frag>.</text>
```

### **Atributos**:

#### *Valores possíveis para o atributo `foreground` (o mesmo vale para `background`, ambas tem suporte a cores hexadecimais):*
```
none -- [0m
black -- [30m
red -- [31m
green -- [32m
gold -- [33m
blue -- [34m
purple -- [35m
cyan -- [36m
fire -- [1;31m
limegreen -- [1;32m
yellow -- [1;33m
lightblue -- [1;34m
lilac -- [1;35m
crystal -- [1;36m
gray -- [1;30m
lightgray -- [1;37m
```
**tenha em mente que essa tabela pode sofrer alterações e que são as cores esperadas para o renderer**

#### *O atributo `font` faz a estilização da fonte através de valores possíveis descritos abaixo:*
```
reset
bold
dim
italic
underline
slow-blink
rapid-blink
reverse                 (marked)
conceal                 (hidden)
strike-through
overline
double-underline
```
---
## Elemento `<tiny>`

`<tiny></tiny>`
Elemento que traduz caracteres de tamanho normal para caracteres minúsculos.

Exemplo:
- Input
```ptml
<tiny>Hello World</tiny>
```

- Output
```cmd
ᴴᵉˡˡᵒ ᵂᵒʳˡᵈ
```

### **Atributos**:

***position***:
Define a posição do texto. Valores possíveis:
```
super               (define como texto superscrito, valor padrão)
sub                 (define como texto subscrito)
```

--- 
## Elemento `<escape>`

`<escape />`
Elemento que define uma escape sequence.

### **Atributos:**

***sequence***:
Define qual escape sequence vai ser usada. Valores possíveis:
```
break                               ('\n', valor padrão)
horizontal-tab                      ('\t')
audible-bell                        ('\a', som de sino audível?)
backspace                           ('\b')
form-feed                           ('\f', move o cursor para o começo da próxima página lógica )
carriage-return                     ('\r', move o cursor para o começo da linha )
vertical-tab                        ('\v')
```

Exemplo:
- Input
```
<text>Lista:</text>
<escape sequence="horizontal-tab" />
<text>- 69 Ketchups</text>
```

- Output
```
List:
    - 69 Ketchups
```

***multiplier***:
Multiplica a quantidade de quebra de linhas pelo número.

Exemplo:
- Input
```ptml
<text>Hello</text>
<escape sequence="break" multiplier="2" />
<text>World</text>
```

- Output
```
Hello\n
\n
World
```

---
## Elemento `<cursor>`

`<cursor />`
Elemento abstrato cujo propósito é estilizar o cursor.

### **Atributos**:

***shape***:
Define o formato do cursor.
```
block
bar
underline
```

***blink***:
Atributo booleano que define se o cursor vai ficar piscando ou não.

***color***:
Define a cor do cursor. Aceita qualquer valor hexadecimal. Valores não-hexadecimais aceitos também:
```
red     (traduz para #f00)
yellow  (traduz para #ff0)
white   (traduz para #fff)
black   (traduz para #000)
teal    (traduz para #0ff)
blue    (traduz para #00f)
pink    (traduz para #f0f)
green   (traduz para #0f0)
purple  (traduz para #50f)
```

***visible***:
Define se o cursor é visível ou não. Valor booleano (true || false).

---
## Elemento `<hr>`

`<hr />`
Elemento que com a função de separar elementos no terminal.

Exemplo:
- Input
```ptml
<column>
    <text>Acima</text>
    <hr orientation="horizontal" />
    <text>Abaixo</text>
</column>
```

- Output
```cmd
Acima
──────────────
Abaixo
```

### **Atributos**:

***orientation***:
Define a orientação da barreira. Valores possíveis:
```
vertical
horizontal
```

***of***:
Define o caractere para fabricação da linha. Valores possíveis:
```
minus               (valor padrão / -, |)
equals              (=, ║)
underline           (_, ▏)
three-dots          (┄, ⢰)
four-dots           (┈, ⢸)
```

---
## `<hr>` VS `<cell>`

```
<hr>                            | <cell>
+ calculo interno mais leve     | - calculo interno mais pesado
- sem continuidade de bordas    | + continuidade de layout de bordas
```
> Legenda: '+' significa pro e '-' significa contra.

---
## Elemento `<row>`

`<row></row>`
Faz juz a uma linha. Seus filhos são distribuídos horizontalmente.

Exemplo:
- Input
```ptml
<row>
    <text foreground="red">Red</text>
    <text>John</text>
</row>
```

- Output
```cmd
RedJohn
```

### **Atributos:**

***gap***:
Define o espaçamento entre um filho e outro no layout. O valor deve ser numérico e inteiro.

- Input
```ptml
<row gap="1">
    <text foreground="red">Red</text>
    <text>John</text>
</row>
```

- Output
```terminal
Red John
```

***align***:
Atributo que alinha um conteúdo horizontalmente pela largura disponível do container pai. Valores possíveis:
```
start               (valor padrão/default)
center 
end
```

Exemplo:
- Input
```ptml
<row gap="1" align="center">
    <text foreground="red">Red</text>
    <text>John</text>
</row>
```

- Output (exemplo em terminal 12cols)
```terminal
|  Red John  |
```

---
## Elemento `<column>`

`<column></column>` 
Faz juz a uma coluna. Seus filhos são distribuídos verticalmente.

Exemplo:
- Input
```ptml
<column>
    <text>A</text>
    <text>B</text>
</column>
```

- Output
```terminal
A
B
```

### **Atributos:**

***gap***:
Define o espaçamento entre um filho e outro no layout. O valor deve ser numérico e inteiro.

Exemplo:
- Input
```ptml
<column gap="1">
    <text foreground="red">Red</text>
    <text>John</text>
</column>
```

- Output
```terminal
Red

John
```

***y-align***:
Atributo que alinha um conteúdo verticalmente pela altura disponível do container pai. Valores possíveis:
```
start               (valor padrão/default)
center 
end
```

Exemplo:
- Input
```ptml
<column gap="1" y-align="end">
    <text foreground="red">Red</text>
    <text>John</text>
</column>
```

- Output (exemplo em terminal 5cols)
```terminal
|  Red|
|     |
| John|
```

---
## Proposta de redesign: elemento `<layer>`

> **Status: proposta conceitual, ainda não implementada nem validada.** A projeção da profundidade no espaço 2D do terminal permanece pendente; portanto, esta seção descreve o modelo desejado, não uma garantia do comportamento atual.

`<row>`, `<column>` e `<layer>` organizam os eixos X, Y e Z, respectivamente. `<layer>` orquestra uma matriz de colunas: cada `<column>` ocupa uma coordenada de profundidade, enquanto mantém seu fluxo vertical normal. O resultado deve ser estático e reproduzível para a mesma árvore e o mesmo tamanho de terminal.

### Sintaxe proposta

O `<layer>` agrupa colunas, como `<row>` e `<column>` agrupam seus próprios filhos. O `index` identifica a profundidade de cada coluna, em vez de identificar o próprio `<layer>`.

```ptml
<layer gap="1" z-align="center">
    <column index="-1">
        <text>Fundo</text>
        <text>Detalhe distante</text>
    </column>
    <column index="0">
        <text>Plano de referência</text>
    </column>
    <column index="1">
        <text>Frente</text>
    </column>
</layer>
```

### Saídas esquemáticas

Os exemplos abaixo usam apenas para ilustração a hipótese de que cada passo em `index` desloca uma célula para baixo e para a direita. Eles mostram posições relativas, sem definir o enquadramento final no terminal.

```ptml
<layer gap="1">
    <column index="-1">
        <text>A</text>
    </column>
    <column index="0">
        <text>B</text>
    </column>
    <column index="1">
        <text>C</text>
    </column>
</layer>
```

Saída ilustrativa:

```text
A
 B
  C
```

Este segundo exemplo ilustra a prioridade quando duas colunas projetam conteúdo sobre a mesma célula: `X`, no índice maior, substitui o `B` nessa posição.

```ptml
<layer gap="1">
    <column index="0">
        <text>AAA</text>
        <text>BBB</text>
    </column>
    <column index="1">
        <text>X</text>
    </column>
</layer>
```

Saída ilustrativa:

```text
AAA
BXB
```

### Modelo de composição

- `index` é um inteiro que representa a posição da coluna no eixo Z. `0` é o plano de referência; índices negativos ficam atrás dele e positivos, à frente.
- Cada coluna direta deve ter um índice único. Índices repetidos tornam a composição ambígua e devem resultar em erro explícito.
- Quando células projetadas ocuparem a mesma posição do terminal, a coluna com o maior `index` prevalece. Assim, a prioridade é determinada pela profundidade, não pela ordem dos elementos no documento.
- O conteúdo interno de cada `<column>` segue as regras verticais desse elemento; `<layer>` não reordena os filhos da coluna.
- `gap` é um inteiro não negativo que controla o espaçamento entre posições consecutivas de profundidade. A unidade visual desse espaçamento depende da projeção ainda pendente.
- `z-align` propõe alinhar a composição projetada no espaço disponível, usando `start`, `center` ou `end`, em paralelo a `align` de `<row>` e `y-align` de `<column>`. O eixo e a área exata de alinhamento precisam ser definidos junto com a projeção.

### Projeção e previsibilidade

Como o terminal é bidimensional, o eixo Z precisa ser projetado em X e Y. Os exemplos acima usam a hipótese de deslocar diagonalmente cada passo de profundidade, com `gap` como deslocamento. A direção, a origem, o tratamento de índices negativos, o enquadramento e o clipping ainda não estão especificados; essas saídas não devem ser tratadas como regra final nem como comportamento implementado.

Depois que a projeção for definida, ela deverá produzir o mesmo posicionamento e a mesma regra de sobreposição para a mesma árvore e viewport. Animação, atualização temporal ou dependência da ordem de renderização não fazem parte deste modelo.

### Diferença para a implementação atual

O código atual exige `index` em cada `<layer>` e extrai camadas para composição sobre o buffer do terminal. Ele não implementa o modelo proposto de `<layer>` contendo `<column index="…">` nem a projeção tridimensional descrita aqui. A sintaxe acima é uma proposta para discussão, não um exemplo funcional da versão atual.

---
## Elemento `<box>`

`<box></box>`
Define um bloco dentro do terminal.

Exemplo:
- Input
```ptml
<box border="single" width="10" height="5">
    <text>Hello World!</text>
</box>
```

- Output
```terminal
┌────────┐
│Hello Wo│
│rld!    │
│        │
└────────┘
```
> não parece mas tanto a altura quando a largura tem o mesmo número de caracteres (5).

### **Atributos:**

***border***:
É um renderer preset que define como a borda vai ser. Em caso de não declaração, o valor padrão é `single`. Valores possíveis:
```
single              (┌ ┐ └ ┘ ─ │)
double              (╔ ╗ ╚ ╝ ═ ║)
bold                (┏ ┓ ┗ ┛ ━ ┃)
strange             (╒ ╕ ╘ ╛ ═ │) 
classic             (┍ ┑ ┕ ┙ ─ │)
rounded             (╭ ╮ ╰ ╯ ─ │)
ascii               (+ - |)
borderless          (tem borda, mas esta invisível)
none
```

***border-color***:
Define a cor da borda. Os valores possíveis são os mesmos do `<text>`.

***align***:
Atributo que alinha um conteúdo horizontalmente pela largura disponível do container pai. Valores possíveis:
```
start               (valor padrão/default)
center 
end
```

--- 
## Elemento `<block>`

`<block></block>`
Define um componente semântico nomeado através de um atributo obrigatório chamado `title`. A diferença chave entre `<box>` e `<block>` é que o conteúdo de `<block>` é tratado como dele, assim poderá no futuro colocar várias seções de botões rádio que não vão conflitarem entre si.

Exemplo:
- Input
```ptml
<block title="Status">
    <column>
        <text>CPU  ███████░░ 73%</text>
        <text>RAM  ████░░░░ 41%</text>
        <text>NET  ▲ 12MB/s</text>
    </column>
</block>
```

- Output
```cmd
┌──Status───────────┐
│ CPU  ███████░░ 73%│
│ RAM  ████░░░░ 41% │
│ NET  ▲ 12MB/s     │
└───────────────────┘
```

### **Atributos**:

***title***:
Define o nome do bloco, sendo um atributo obrigatório de ter na declaração, mas seu valor pode ser nulo.
```ptml
<block title="">
    <text>Hello World!</text>
</block>
```

***border***:
É um renderer preset que define como a borda vai ser. Em caso de não declaração, o valor padrão é `single`. Valores possíveis:
```
single              (┌ ┐ └ ┘ ─ │)
double              (╔ ╗ ╚ ╝ ═ ║)
bold                (┏ ┓ ┗ ┛ ━ ┃)
strange             (╒ ╕ ╘ ╛ ═ │) 
classic             (┍ ┑ ┕ ┙ ─ │)
rounded             (╭ ╮ ╰ ╯)
ascii               (+ - |)
borderless          (tem borda, mas esta invisível)
none
```

***border-color***:
Define a cor da borda. Os valores possíveis são os mesmos do `<text>`.

***align***:
Atributo que alinha um conteúdo horizontalmente pela largura disponível do container pai. Valores possíveis:
```
start               (valor padrão/default)
center 
end
```

Exemplo:
- Input
```ptml
<block title="Name" align="start">
    <text foreground="red">Red</text>
    <text>John</text>
</block>
```

- Output (exemplo em terminal 12cols)
```terminal
┌ Name ───┐
│Red John │
└─────────┘
```

--- 
## Elemento `<terminal>`

`<terminal></terminal>`
Referencia ao terminal, servindo como um viewport root.

### **Atributos**:

***x-align/y-align***:
Atributo que alinha um conteúdo horizontalmente/verticalmente pela largura/altura do terminal respectivamente. Valores possíveis:
```
start
center
end
```

***window-title***:
Atributo que permite alterar o texto da barra de título da janela do terminal.

***icon-name***:
Atributo que permite alterar o texto da aba/ícone do terminal.

***foreground/background***:
Define uma nova cor padrão para o terminal, com suporte a hexadecimal. Valores legíveis:
```
red       (traduz para #ff0000)
yellow    (traduz para #f0f000)
white     (traduz para #ffffff)
black     (traduz para #000000)
teal      (traduz para #00f0f0)
blue      (traduz para #0000ff)
pink      (traduz para #f000f0)
green     (traduz para #00ff00)
purple    (traduz para #5500ff)
```

---
## Elemento `<cell>`

`<cell></cell>`
Faz a grid cell divindo o elemento-pai concreto (elemento-pai que desenha no CMD (block/box). Column e Row são apenas elementos de display, como seus filhos serão dispostos) conforme a quantidade de seus irmãos. 

Exemplo .1 Sem Cell:
- Input
```ptml
<block title="Cardapio">
    <column>
        <row>
            <text>Tilapia Cozida</text>
        </row>
        <row>
            <text>Pao de Batata</text>
        </row>
    </column>
</block>
```

- Output
```cmd
┌ Cardapio ──────┐
│ Tilapia Cozida │
│ Pao de Batata  │
└────────────────┘
```

Exemplo .1 Com Cell:
- Input
```ptml
<block title="Cardapio">
    <column>
        <row>
            <cell>
                <text>Tilapia Cozida</text>
            </cell>
        </row>
        <row>
            <cell>
                <text>Pao de Batata</text>
            </cell>
        </row>
    </column>
</block>
```

- Output
```cmd
┌ Cardapio ──────┐
│ Tilapia Cozida │
├────────────────┤
│ Pao de Batata  │
└────────────────┘
```

Exemplo .2 Sem Cell:
- Input
```ptml
<block title="Cardapio">
    <row gap="1">
        <cell>
            <text>Tilapia Cozida</text>
        </cell>
        <cell>
            <text>Pao de Batata</text>
        </cell>
    </row>
</block>
```

- Output
```cmd
┌ Cardapio ──────────────────┐
│Tilapia Cozida Pao de Batata|
└────────────────────────────┘
```

Exemplo .2 Com Cell:
- Input
```ptml
<block title="Cardapio">
    <row>
        <cell>
            <text>Tilapia Cozida</text>
        </cell>
        <cell>
            <text>Pao de Batata</text>
        </cell>
    </row>
</block>
```

- Output
```cmd
┌ Cardapio ────┬─────────────┐
│Tilapia Cozida│Pao de Batata|
└──────────────┴─────────────┘
```

Exemplo .3:
- Input
```ptml
<block title="Cardapio">
    <column>
        <row>
            <cell>
                <text>Tilapia Cozida</text>
            </cell>
            <cell>
                <text>Pao de Batata</text>
            </cell>
        </row>
    </column>
    <column>
        <row>
            <cell>
                <text>Tilapia, Ervas.</text>
            </cell>
            <cell>
                <text>Pao, Batata.</text>
            </cell>
        </row>
    </column>
</block>
```

- Output
```cmd
┌ Cardapio ──────┬────────────────┐
│ Tilapia Cozida │ Tilapia, Ervas.│
├────────────────┼────────────────┤         
│ Pao de Batata  │ Pao, Batata.   │
└────────────────┴────────────────┘
```

Exemplo .4 (Ocorre atualmente):
- Input
```ptml
<block title="Cardapio">
    <column>
        <row>
            <cell>
                <text>Tilapia Cozida</text>
            </cell>
            <cell>
                <text>Pao de Batata</text>
            </cell>
        </row>
    </column>
    <column>
        <row>
            <cell>
                <text>Tilapia, Ervas.</text>
            </cell>
        </row>
    </column>
</block>
```

- Output
```cmd
┌ Cardapio ──────┬────────────────┐
│ Tilapia Cozida │ Tilapia, Ervas.│
├────────────────┼────────────────┤         
│ Pao de Batata  │                │
└────────────────┴────────────────┘
``` 

> Como observado, uma quantidade declarada de células com contagem ímpar, gera uma célula fantasma sem nada para segurar o espaço que uma célula declarada seguraria.

> OBS: Como toda célula, a divisão é feita de forma proporcional, ou seja, nunca se divide por números ímpares.

Exemplo 1:
- Input
```ptml
<box>
    <cell></cell>
</box>
```

- Output
```
┌┬┐
││|
└┴┘
```

Exemplo 2:
- Input
```ptml
<box>
    <cell></cell>
    <cell></cell>
</box>
```

- Output
```
┌┬┐
││|
└┴┘
```
> Sim, o mesmo output do anterior

Exemplo 2:
- Input
```ptml
<box>
    <cell></cell>
    <cell></cell>
    <cell></cell>
</box>
```

- Output
```
┌┬┐
│││
├┼┤         
│││
└┴┘
```

### **Atributos**:

***fair-distribution***:
Atributo booleano que determina como será feita a divisão do tamanho das células. Quando `true`, todas as células tem o mesmo tamanho. Por outro lado, quando `false`, as células tem tamanho adequado para confortar o conteúdo dentro.

---
## Elemento `<spinner>`

`<spinner></spinner>` ou `<spinner />`
Elemento que cria um spinner no terminal. 

> Esse componente não funciona com o comando `run`, use o comando `watch`.

Exemplo:
- Usage
```ptml
<row>
    <spinner type="ascii" interval="269ms" duration="3laps" completed="check"/>
</row>
```

### **Atributos**:

***type***:
Define o tipo de `<spinner>` a ser usado. Seu valor padrão é `braille`. Valores possíveis:
```
braille         (⠋ ⠙ ⠹ ⠸ ⠼ ⠴ ⠦ ⠧ ⠇ ⠏)
dots            (⣾ ⣽ ⣻ ⢿ ⡿ ⣟ ⣯ ⣷)
waiting         (. .. ... ....)
burger          (- = ≡)
beam            (= == ===) -- ([=  ] [== ] [===] [ ==] [  =])       ! NÃO FUNCIONA PORQUE O PRIMEIRO FRAME POSSUI 5 CARACTERES
ascii           (| / - \)
circle          (◐ ◓ ◑ ◒)
square          (◰ ◳ ◲ ◱)
moon            (◜ ◝ ◞ ◟)
arrow           (← ↖ ↑ ↗ → ↘ ↓ ↙)
bounce          (⠁ ⠂ ⠄ ⠂)
fill            (▁ ▂ ▃ ▄ ▅ ▆ ▇ █)
```

***interval***:
Define o intervalo de tempo entre um frame e outro da animação em ms (milissegundos). Seu valor padrão é definido como **250ms**. 
Seu valor não pode ser negativo ou nulo. Em caso de ser negativo, haverá a conversão para positivo e um aviso será emitido no terminal. Já ao ser nulo, o intervalo é definido para o valor padrão e um aviso também é emitido no terminal.

***duration***:
Define por quanto tempo o `<spinner>` vai ficar girando em ms (milissegundos). Após o tempo expirar, o `<spinner>` para e é substituido pelo caractere `✓` por padrão. Valores negativos farão com que o `<spinner>` não pare de girar. Valor padrão está definido para 3000ms. Unidades além do ms que podem ser usadas:
```
ms              (milissegundos)
s               (segundos)
laps             (voltas)
```

```
Lap é calculado pela multiplicação da quantidade de frames pelo intervalo. Então se um tipo de spinner tem 4 frames a conta seria:
    qtd_frames * interval_int = total_duration
    
    4 * 250ms = 1000ms
```

***completed***:
Define o que deve fazer ao ser completado. Por padrão, é colocado o caractere `✓` (alias para `check`), mas é possível colocar qualquer caractere desejado. Alias possíveis:
```
check                           (✓)
error                           (✖)
star                            (✱)
cog                             (⚙)
bright                          (✦)
```

***foreground/background***:
Define a cor da fonte/fundo. Seu valores possíveis estão definidos no elemento `<text>`.

### IGNORE POR ENQUANTO!
***until-task***: 
Define que o spinner vai continuar girando até que uma função termine de ser executada.

---
## Elemento `<snippet>`

`<snippet></snippet>`
É um elemento usado para salvar configurações de atributos para serem usados depois, evitando repetições. O atributo `id` é indispensável para criar um `<snippet>`.

Exemplo:
- Declaration
```pmtl
<snippet id="warning-text">
    foreground="black"
    background="red"
    font="bold"
</snippet>
```

- Usage
```ptml
<text snippet="warning-text">!! Erro !!</text>
```

Exemplo .2:
- Declaration
```pmtl
<snippet id="warning-text">
    foreground="black"
    background="red"
    font="bold"
</snippet>
```

- Usage
```ptml
<box snippet="warning-text">
    <text>!! ERRO !!</text>
</box>
```

> Esse exemplo gera um aviso no terminal, sobre os atributos não pertencerem ao box, mas isso não impede a geração do UI, apenas impede a estilização através do `<snippet>`.

### Herança

Um snippet pode herdar outro snippet através do atributo `extends`.

- Exemplo correto:
```ptml
<snippet id="container">
    border="ascii"
</snippet>

<snippet id="container-2" extends="container">
    border-color="fire"
</snippet>

<box snippet="container-2">
    ...
</box>
```

- Exemplo errado:
```ptml
<snippet id="container">
    border="ascii"
</snippet>

<snippet id="container-2" extends="container">
    border="classic"
</snippet>

<box snippet="container-2">
    ...
</box>
```

> Esse é um comportamento de polimorfismo que vai ser ignorado. Sendo assim, a borda final será ascii de qualquer jeito.

### Polimorfismo

Através do atributo `override`, é possível sobrescrever valores de atributos de snippet, desde que estejam declarados explicitamente.

- Exemplo correto:
```ptml
<snippet id="container">
    border="ascii"
</snippet>

<snippet id="container-2" extends="container" override="true">
    border="classic"
</snippet>

<box snippet="container-2">
    ...
</box>
```

> A borda final do `<box>` será do tipo `classic`.


- Exemplo correto .2:
```ptml
<snippet id="container">
    border="ascii"
    border-color="fire"
</snippet>

<snippet id="container-2" extends="container" override="true">
    border="classic"
</snippet>

<box snippet="container-2">
    ...
</box>
```

> Aqui a `<box>` terá como borda final do tipo `classic` e colorida com a cor correspondente ao `fire`. 

- Exemplo incompleto:
```ptml
<snippet id="container">
    border="ascii"
</snippet>

<snippet id="container-2" extends="container" override="true">
    border-color="fire"
</snippet>

<box snippet="container-2">
    ...
</box>
```

> Nesse caso, o `override` não está fazendo nada. Foi declarado em vão e não faz a sobrescritura de nenhum dos atributos declarados dentro do `snippet id="container-2"`.
> Ou seja, o resultado final é `border="ascii" border-color="fire"`.

**Obs**: o atributo `override` faz sobrescritura APENAS daqueles atributos definidos tanto no snippet pai, quanto no snippet filho.

### **Atributos**:

***id***:
Atributo que define um crachá especial para o snippet. Atributo obrigatório de ter.

***extends***: 
Atributo que herda atribuições de outras tags `<snippet>` através de seus Id's.

Exemplo:
- Declaration
```ptml
<snippet id="danger">
    foreground="red"
</snippet>

<snippet id="fatal" extends="danger">
    font="bold"
</snippet>
```

***override***:
Permite a sobrescritura de atributos do `snippet` herdado.

- Exemplo de comportamento indefinido:
```ptml
<snippet id="container" override="true">
    border="ascii"
</snippet> 

<box snippet="container">
    ...
</box>
```

> Nesse caso, o `override` não terá nenhum efeito no `snippet`, o atributo então vai ser ignorado.

***snippet***:
Atributo que todos os elementos possuem e que faz a adição dos atributos resumidos no elemento `<snippet>`.
> OBS.1: Se o `<snippet>` tiver atributos que o elemento não possui, exemplo `padding` para `<text>`, a execução não será interrompida, mas um aviso será gerado no terminal para deixar claro que aquele atributo não existe para tal elemento.

### Atributos Errados

Quando um elemento implementa um snippet com atributos que não o pertencem, vai ser gerado uma mensagem de aviso no terminal, mas a execução continuará com os atributos corretos do snippet sendo implementados no elemento.

- Exemplo:
- Input
```ptml
<?ptml encoding="UTF-8" terminal-resize="static"?>
<snippet id="container">
    border="ascii"
    shadow="left"
</snippet>

<terminal x-align="start">
    <box snippet="container">
        <row id="teste-row" gap="1">
            <text id="teste">TESTE</text>
        </row>
    </box>

    <code defer="true">
        local row = PTML.QueryElementById("teste-row")
       
        local el = PTML.CreateElementReference("text", nil)
        el.Value = "123"

        PTML.AppendChild(row, el)
    </code>
</terminal>
```

- Output
```cmd
[warning] O atributo 'shadow' não existe para o elemento box.
+---------+
|TESTE 123|
+---------+
```

---
### IGNORE POR ENQUANTO!
## Elemento `<title>`

`<title></title>`
Elemento com o objetivo de gerar letras grandes, visualmente marcantes, usando caracteres do terminal. Foi usado a ferramenta FIGlet (InASCII) para fazer os títulos.

Exemplo:
- Input
```ptml
<title>ELS</title>
```

- Output
```cmd
███████ ██      ███████
██      ██      ███
██████  ██      ███████
██      ██          ███
███████ ███████ ███████
```

### **Atributos**:

***orientation***:
Declara o tipo de hipertexto (basicamente a orientação das letras, se é horizontal ou vertical). Valores possíveis:
```
horizontal             (valor padrão)
vertical              
```

***shadow***:
Define se há ou não sombreado e também define a direção de projeção da sombra. Valores possíveis:
```
none
left
right
top
bottom
```

***shadow-style***:
Atribui uma estilização própria para a sombra (basicamente muda o caractere que cria a sombra). Valores possíveis:
```
single              (┌ ┐ └ ┘ ─ │, valor padrão)
double              (╔ ╗ ╚ ╝ ═ ║)
bold                (┏ ┓ ┗ ┛ ━ ┃)
strange             (╒ ╕ ╘ ╛ ═ │) 
classic             (┍ ┑ ┕ ┙ ─ │)
rounded             (╭ ╮ ╰ ╯ ─ │)
ascii               (+ - |)
```

Exemplo .1:
- Input
```ptml
<title shadow="left" shadow-style="single">PTML</title>
```

- Output
```cmd
┌████   ─█████  │█  │█  ┌██
│█  ─█    │█    │██─██  │██
│████     │█    │█─█│█  │██
│█        │█    │█  │█  │██
│█        │█    │█  │█  └███████
```

---
## Elemento `<char>`

`<char />`
Elemento usado para prerenderização de caracteres especiais.

Exemplo:
- Input
```ptml
<text>Copyright <char codename="copyright"/> - All rights reserved</text>
```

- Output
```cmd
Copyright © - All rights reserved
```

***codename***:
Define qual caractere especial vai ser renderizado. Valores possíveis:
```
copyright           (© Alt + 0169)
rights-reserved     (® Alt + 0174)
trade-mark          (™ Alt + 0153)
service-mark        (℠)
phonogram           (℗)
celsius             (℃)
fahrenheit          (℉)
number              (№)
section             (§)
nul                 (␀)
esc                 (␛)
del                 (␡)
infinite            (∞)
integral            (∫)
empty               (∅)
object              (￼)
```

---
## Elemento `<list>`

`<list></list>`
Elemento usado para descrever listas.

### **Atributos**:

***ofstyle***:
Define como a lista será escrita.
```
unorder                     (não ordenada: -, -, -)
bullet                      (○, ○, ○; valor padrão)
enum                        (1., 2., 3.)
lower-alphabet              (a., b., c.; continua como aa. após z.)
upper-alphabet              (A., B., C.; continua como AA. após Z.)
```

***before/after***:
Descreve o que deve vir antes ou depois do caractere de estilização (*ofstyle*) da lista. `before` indica qual texto virá antes da estilização, ja o `after` indica qual texto virá depois. 

Cada filho direto de um `<row>` ou `<column>` dentro de `<list>` representa um item; o container define a disposição dos itens. Sem `<row>` ou `<column>`, os filhos diretos da lista são dispostos horizontalmente.

Exemplo:
- Input
```ptml
<column>
    <text>How to use `HTML`:</text>
    <list ofstyle="enum" before="Step " after=" ">
        <column>
            <text>Create a HTML file.   </text>
            <text>Configure DOM.        </text>
            <text>Open file on browser. </text>
        </column>
    </list>
</column>
<!-- Nesse caso, <list> está descrevendo uma lista, onde <column> ordena os itens em coluna e <text> representa cada item separadamente -->
```

- Output
```
How to use `HTML`: 
Step 1. Create a HTML file.
Step 2. Configure DOM.
Step 3. Open file on browser.
```

> Expected behaviour: before + marcador + after + conteúdo

---
## Elemento `<notification>`

`<notification></notification>`
Elemento usado para gerar notificações no terminal.

> Tenha em mente que talvez alguns desses atributos não funcionem ou funcionem de forma de maneiras inesperadas devido ao ambiente em que o PTML estiver sendo executado. Como exemplo mesmo, no Visual Studio Code, a notificação de urgência descrita como `low` não aparece, enquanto que as outras geram notificações normalmente. 
> Também deves saber que o sistema de notificações usado nesse elemento é o OSC 99, o qual não é implementado por todos os terminais.

Exemplo:
- Input
```ptml
<notification>
    Check out my Github! `https://github.com/rafael-serafin1`
</notification>
```

### **Atributos**:

***from***:
Define de quem veio a notificação. Valor padrão `PTML`.

***urgency***:
Define a urgência da notificação. Valores possíveis:
```
low                     (valor padrão)
medium
high
```

***title***:
Descreve um título para a notificação. Valor padrão `Portable Terminal Markup Language`.

***focus***:
Define se deve ou não focar no terminal que gerou a notificação. Use `true/false`. Valor padrão definido como `false`.

***sound***:
Define qual som vai ser produzido assim que gerada a notificação. Valores possíveis:
```
system                      (valor padrão)
silent
error
warn
warning
info
question
```
Valores de som não reconhecidos são tratados como `system`.

***scope-style***:
**BUGADO**
Define o escopo de estilização. Existe apenas para adicionar estilizações traduzidas para Markdown, já que essa tag também funciona no terminal integrado do VS Code. Valores possíveis:
```
terminal            (valor padrão)
markdown            
```

---
## Elemento `<code>`

`<code></code>`
Elemento usado para inferir ou referenciar scripts executáveis. Os scripts são escritos em Lua, utilizando o interpretador MoonSharp.

Ele permite executar pedaços de código (conteúdo encapsulado entre a tag `<code>` ou conteúdo de um arquivo referenciado via atributo `src`) que podem manipular e editar o DOM do PTML.    

Exemplo:
- Input
```ptml
<text id="texto"></text>
<code>
    local message = "Hello, World!"

    txtElement = PTML.FindById("texto")       
    -- retorna 'nil' se não existir um elemento com o id especificado
    -- retorna uma referência ao elemento no DOM

    txtElement.value = message

    print("Script executado com sucesso!")
</code>
```

- Outputs
```cmd
Hello, World!
```

Em um outro terminal:
```cmd
Script executado com sucesso!
```

### **Atributos**:

***src***:
Define o caminho para um arquivo de script externo. Se não houver, executar o script escrito dentro do elemento.

A extensão do arquivo deve ser `.lua`, se não vai gerar um runtime error apontando a ausência da extensão para o desenvolvedor.

***execute-method***:
Define como o script externo deve ser carregado e executado. Valores possíveis:
```
seq                 (instrui o PTML a executar o script de forma sequêncial (se tiver outros scripts marcados com 'seq' para executar, eles entraram em uma fila FIFO de execução), valor padrão)
async               (instrui o PTML a executar o script de forma assíncrona)
```

***defer***:
Define se a execução do script deve ser adiada até que o processamento completo do documento PTML seja concluído. Quando `true`, o script será agendado para execução após a construção do DOM. Quando `false`, poderá ser executado durante o processamento do documento.

---
### IGNORE POR ENQUANTO!
## Elemento `<signal>`

`<signal />`
Elemento com handling de eventos relacionados ao cursor do mouse.

Exemplo:
- Input
```ptml
<signal type="button" handler="doSmth()" alt="Click here!" />
```

- Output
```cmd
[Click here!]
```

### **Atributos**:

***type***:
Define a maneira como o sinal vai ser enviado. Valores possíveis:
```
button              (valor padrão)
switch              (interruptor liga/desliga)
radio               (permite apenas um dos sinais de um conjunto radio ser marcado)
detector            (quando o mouse passar por cima)
```

***alt***:
Define o texto dentro do componente.

***handler***:
Define a função que vai ser executada assim que o sinal for interpretado.

--- 
### IGNORE POR ENQUANTO!
## Elemento `<input>`

`<input></input>` ou `<input />`
Elemento que recebe valores em formato de string.

Exemplo:
- Input
```ptml
<input placeholder="Click here!" width="28" />
```

- Output
```cmd
[Click here!               ]
```

### **Atributos**:

***placeholder***:
Coloca um texto explícito em formatação DIM dentro do input. Tem como valor default, um caractere escondido.

***max***:
Define o tamanho máximo possível da string do `input`.

---
### IGNORE POR ENQUANTO!
## Elemento `<entity>`

`<entity></entity>` ou `<entity />`
Representa uma entidade no terminal.

### **Atributos**:

***name***:
Define o nome da entidade.

---
### IGNORE POR ENQUANTO!
## Elemento `<bind>`

`<bind></bind>` ou `<bind />`

### **Atributos**:

***from***:
Define de onde aponta.

***to***:
Define para onde aponta.

***linkage***:
Define o tipo de ligação que as entidades terão. Valores possíveis:
```
arrow                   (e1 ----> e2)
mutual-arrow            (e1 <---> e2)
relationship            (e1 --<...>-- e2)
```

***relation***:
Descreve a relação entre as duas entidades.

--- 
## Elemento `<tree>`

`<tree />`  
Elemento que desenha uma árvore de diretórios no terminal.

### **Atributos**:

***path***:
Caminho relativo ou absoluto da raiz.

***root-limit***:
Limite de filhos exibidos em cada diretório. Quando omitido, o padrão é `5`. Itens com atributo oculto ou de sistema não são exibidos e não entram na contagem do limite.

O caminho relativo é resolvido a partir do diretório de trabalho atual do processo. O caminho é obrigatório, e o nome da raiz é exibido na primeira linha. A árvore lista diretórios antes de arquivos e ordena os nomes alfabeticamente, usando conectores Unicode. Links para diretórios são listados, mas seus destinos não são percorridos. Quando um diretório tem mais filhos que o limite, uma linha informa quantos itens foram omitidos.

---
### IGNORE POR ENQUANTO!
## Elemento `<graphs>`

`<graphs></graphs>` ou `<graphs />`
Representa um plano cartesiano de coordenadas.

### **Atributos**:

***x-coordinates/y-coordinates***:
Define o valor limite para o crescimento do plano.

Exemplo.1:
- Input
```ptml
<graphs x-coordinates="10"/>
```

- Output
```cmd
   y
   ↑
   │ 
   │
   │
   │
   ┼────────────┼→ x
  0             10
```

Exemplo.2:
- Input
```ptml
<graphs x-coordinates="15" y-coordinates="30" />
```

- Output
```cmd
   y
   ↑
30 ┼
   │
   │
   │
   ┼────────────┼→ x
  0             15
``` 

***scale***:
Escala o tamanho do gráfico conforme o número entrado. Valores possíveis:
```
auto                                 (renderiza do tamanho necessário)
Nº%                                  (valor associado ao elemento-pai substituindo Nº por número --> percentage. Exemplo: 40%)
```

---
### IGNORE POR ENQUANTO!
## Elemento `<function>`

`<function></function>` ou `<function />`
Elemento que descreve uma função matemática para planos cartesianos.

Exemplos de valores a serem usados em `<function>`
```
x
Nx
x^N
x*N
x/N
x-N
x^N + N*x + C
log(2, x)
log(10, x)
ln(x)
...
```

> **x** representa as posições marcadas no eixo X do gráfico.
> **C** significa constante e deve ser trocada por um número qualquer 

Exemplo: 
- Input
```ptml
<graphs scale="auto" x-coordinates="15">
    <function>x^2 + 5x + 3</function>
</graphs>
```

- Output
```cmd
     y
     ↑
     │           ○
     │       ○
     │   ○ 
     ┼───┼───┼───┼→ x
    0    5    10  15
```

> O gráfico é definido pelo elemento `<graphs>`, mas os pontos/curvas dentro dele são definidos pelo elemento `<function>`

---
## Elemento `<progress>`

`<progress />`
Elemento que cria uma barra de progresso no terminal.

Exemplo:
- Input
```ptml
<row gap="1">
    <text>Progresso:</text>
    <progress value="50" max="100"/>
</row>
```

- Output
```
Progresso: █████░░░░░ 50%
```

### **Atributos:**

***style***:
Estilização da barra de progresso. Valores possíveis:
```
blocks                      (█ ▒ ░ - valor padrão)
dots                        (● ◍ ○)
square                      (■ ◩ □)
tiny-square                 (▪ ◾ ▫)
rhombus                     (◆ ◈ ◇)
```

***max***:
Valor máximo do progresso. Valor padrão 100.

***value***:
Valor atual do progresso. Valor padrão 0.

***show-value***:
Valor booleano para mostrar ou não porcentagem. Valor possíveis:
```
true
false               (valor padrão)
```
 
--- 
## Elemento `<frame>`

`<frame></frame>`
Elemento concreto com foco em enquadrar o conteúdo dentro.

Exemplo:
- Input
```ptml
<frame>
    <text>Hello World!</text>
</frame>
```

- Output
```
⌜            ⌝
 Hello World!
⌞            ⌟
```

### **Atributos:**

***framework***;
Estilização do enquadramento. Valores possíveis:
```
bold                (▛ ▜ ▙ ▟)
pixels              (▞ ▚ ▚ ▞)
cubic               (▅ ▅ ▅ ▅)
point               (▘ ▝ ▖ ▗)
border              (╭ ╮ ╰ ╯)
picture             (◜ ◝ ◟ ◞)
photograph          (⌜⌝ ⌞⌟ valor padrão)
pythagoras          (◤ ◥ ◣ ◢)
arrow               (↘ ↙ ↗ ↖)
ascii               (/ \ \ /)
``` 

***frame-color***:
Define a cor do enquadramento. Valores possíveis:
```
none 
black 
red 
green 
gold 
blue 
purple
cyan 
fire
limegreen 
yellow 
lightblue 
lilac 
crystal 
gray 
lightgray
```

***align***:
Atributo que alinha um conteúdo horizontalmente pela largura disponível do container pai. Valores possíveis:
```
start               (valor padrão/default)
center 
end
```

Exemplo:
- Input
```ptml
<frame framework="photograph" width="10" align="center">
    <row gap="1">
        <text foreground="red">Red</text>
        <text>John</text>
    </row>
</frame>
```

- Output (exemplo em terminal 12cols)
```terminal
⌜          ⌝
  Red John  
⌞          ⌟
```

---
### IGNORE POR ENQUANTO!!   
## Elemento `<include>`

`<include />`
Elemento que renderiza o conteúdo de um arquivo PTML alvo.

### **Atributos**:

***src***:
Define a fonte do conteúdo.

***implement-rule***:
Define oque será incluído ao arquivo. Valores possíveis:
```
snippet-only
...
```

---
### IGNORE POR ENQUANTO!!
## Elemento `<carousel>` 

`<carousel></carousel>`
Elemento que define um carrossel de slides que avança o `<slide>` ou `<layer>` conforme o sinal recebido. Sempre começa com o primeiro filho declarado no PTML, não é possível combinar layers com slides.

### **Atributos**:

***mf-signal***:
Define o sinal para avançar o slide.

***sb-signal***:
Define o sinal para recuar o slide.

Valores possíveis para ambos:
```
keybind->
keybind-<
keybind-D
keybind-A
crtl+l
crtl+n
alt+c
alt+v
```

---
### IGNORE POR ENQUANTO!!
## Elemento `<slide>`

`<slide></slide>`
Elemento que define o comportamento dos filhos como sendo de um slide. Desenha apenas quando o `<carousel>` avança para seu slide.

---
### IGNORE POR ENQUANTO!!
## Elemento `<toast>`

`<toast></toast>`
Elemento abstrato que renderiza temporariamente os componentes definidos dentro da sua estrutura.

Exemplo:
- Input
```ptml
<toast duration="3s">
    <text>Esse texto vai ficar aparecendo por apenas 3 segundos.</text>
</toast>
```

- Output
```cmd
Esse texto vai ficar aparecendo por apenas 3 segundos.
```

### **Atributos**:

***delay***:
Atribui um pequeno delay antes de mostrar a mensagem.

***duration***:
Duração extendida do texto em tela, Valor padrão '1000ms'.

******

---
### IGNORE POR ENQUANTO!!
## Elementos `<nav>` & `<tab>`

`<nav></nav>`
Elemento que define uma forma de renderização.

`<tab></tab>`
Elemento que define uma página para renderização.

Exemplo:
- Input
```ptml
<nav type="tabs">
    <tab name="Home">
        ...
    </tab>
    <tab name="Docs">
        ...
    </tab>
    <tab>
        ...
    </tab>
</nav>
```

- Output
```
Home* | Docs | unnamedTab-1

... (conteúdo renderizado do <tab name="Home">)
```

### **Atributos**:

#### `<nav>`

***type***: 
Define o tipo de navegação. Valor possíveis:
```
tabs            (renderiza diferentes páginas conforme o índice da keybind) 
pager           (renderiza uma única página de forma que seu conteúdo não ultrapasse o tamanho total do buffer)
```

***foward-keybind/backward-keybind***:
Define a tecla responsável pela renderização. Valores possíveis:
```
arrow-up                            (padrão foward-keybind)
arrow-down                          (padrão backward-keybind)
left-shift
right-shift
alt
alt-gr
left-ctrl
right-ctrl
tab
```

#### `<tab>`

***name***:
Define o nome da página. Valor padrão para ausência é `unnamedTab-{contagem_de_tabs_com_name_ausente}`
> É mais importante no contexto de navegação com `tabs`.

#### Exemplo
```ptml
<?ptml encoding="UTF-8" terminal-resize="static"?>
<code>
function helloWorld() 
    local instance = PTML.terminal.newInstace()
    instance.focus = true
    instance.write("Hello, World!")
end
</code>
<terminal>
    <column>
        <row>
            <nav type="pager">
                <tab>
                    <tree src="backend/" />
                </tab>
            </nav>
        </row>
        <row>
            <text>Ação: </text>
            <signal type="scanner" handler="helloWorld()" alt="Loading..." />
        </row>
    </column>
</terminal>
```
---
### IGNORE POR ENQUANTO!
## Elemento `<modal>`

`<modal></modal>`
Elemento abstrato que define um modal popup.
