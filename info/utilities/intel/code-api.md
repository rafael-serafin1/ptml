--
# API do Elemento `<code>`
--

Funções disponíveis:
| Função | O que faz |
|-|-|
| `FindById(id string)` | Acha um elemento pelo ID e retorna um objeto. | 
| `GetElementById(id string)` | Mesma coisa. |

---
Exemplo:
```lua
local outputTextNode = PTML.FindById("output")
outputTextNode.value = "OK!"

-- '.value' representa o conteúdo de um elemento
```