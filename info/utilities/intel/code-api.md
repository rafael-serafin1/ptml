--
# API do Elemento `<code>`
--

Funções disponíveis:
| Função | O que faz | Status |  
|:-|:-|:-|
| `FindByNodeId(nodeId NodeId)`                                                     | Acha um elemento no documento pelo seu NodeId. É mais usado para coisas internas.                     | Done |
| `QueryElementById(id string)`                                                     | Acha um elemento pelo ID e retorna um objeto.                                                         | Done |
| `QueryElementByName(name string)`                                                 | Acha o primeiro elemento pelo nome e retorna um objeto ou nil.                                        | Done | 
| `GetParent(element Element)`                                                      | Retorna o parente encontrado do elemento, retorna `nil` se não houver nenhum parente.                 | Done |
| `GetChildren(element Element)`                                                    | Retorna os filhos de um elemento, retorna `nil` se não houver nenhum filho.                           | Done |
| `FindAttributeFromElement(attribute string, element Element)`                     | Consulta um atributo de um elemento e retorna seu valor atual.                                        | Done |
| `SetAttributeValue(attribute string, value string, element Element)`              | Define o valor de um atributo.                                                                        | Done |
| `AppendChild(parent Element, child Element)`                                      | Adiciona um novo elemento-filho ao parente.                                                           | Done |
| `CreateElementReference(kind string, attributes Dictionary<string, string>)`      | Cria uma referência de um elemento PTML órfão (sem parente) e retorna o objeto ou nil se a criação não foi bem sucedida.  | Done |

Propriedades do ElementReference:
| Atributo | Propriedade | Função |
|-|-|-|
| `.NodeId`         | get               | Retorna o Node Id do elemento.                                    |
| `.Kind`           | get/private set   | Obtém o tipo do elemento (ElementNode, DocumentNode, TextNode).   |
| `.Id`             | get               | Obtém o valor do atributo `id`.                                   |
| `.Value`          | get/set           | Obtém ou altera o valor de TextNode de um elemento.               |
| `.Attributes`     | get               | Obtém os atributos atuais.                                        |

---
Exemplo:
```lua
local outputTextNode = PTML.QueryElementById("output")
outputTextNode.Value = "OK!"
```