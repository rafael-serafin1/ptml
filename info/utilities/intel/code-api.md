--
# API do Elemento `<code>`
--

Funções disponíveis:
| Função | O que faz |
|-|-|
| `FindById(id string)`                                                 | Acha um elemento pelo ID e retorna um objeto. | 
| `FindByName(name string)`                                             | Acha o primeiro elemento pelo nome e retorna um objeto ou nil. |
| `FindByNodeId(nodeId NodeId)`                                         | Acha um elemento no documento pelo seu NodeId. É mais usado para coisas internas. |
| `QueryElementById(id string)`                                         | Mesma coisa, mas prefira usar esse. |
| `QueryElementByName(name string)`                                     | Mesma coisa, mas prefira usar esse. | 
| `GetParent(element Element)`                                          | Retorna o parente encontrado do elemento, retorna `nil` se não houver nenhum parente. |
| `GetChildren(element Element)`                                        | Retorna os filhos de um elemento, retorna `nil` se não houver nenhum filho. |
| `FindAttributeFromElement(attribute string, element Element)`         | Consulta um atributo de um elemento e retorna seu valor atual. |
| `SetAttributeValue(attribute string, value string, element Element)`  | Define o valor de um atributo. |
| `AppendChild(parent Element, child Element)`                          | Adiciona um novo elemento-filho ao parente. |

Propriedades do ElementReference:
| Atributo | Propriedade | Função |
|-|-|-|
| `.value`  | get/set           | Obtém ou altera o valor de TextNode de um elemento.               |
| `.kind`   | get/private set   | Obtém o tipo do elemento (ElementNode, DocumentNode, TextNode).   |
| `.id`     | get               | Obtém o valor do atributo `id`.                                   |
| `.NodeId` | get               | Retorna o Node Id do elemento.                                    |

---
Exemplo:
```lua
local outputTextNode = PTML.QueryElementById("output")
outputTextNode.value = "OK!"

-- '.value' representa o conteúdo de um elemento
```