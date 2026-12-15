function fat(x)
    if (x == 0) then
        return 1
    else
        return x * fat(x - 1)
    end
end

local num = 5

local label = PTML.QueryElementByName("text")
label.Value = "O Fatorial de " .. tostring(num) .. " é: "

local outputable = PTML.QueryElementById("output")
local Fat = fat(num)
outputable.Value = tostring(Fat)


local teste = PTML.QueryElementById("TESTE")

local parente = PTML.GetParent(teste)
local childs  = PTML.GetChildren(teste)

teste.Value = "Node ID: " .. tostring(teste.NodeId) .. " | Id: " .. teste.Id .. " | Kind: " .. teste.Kind .. " | Parente: " .. tostring(parente.Kind)
print(PTML.FindAttributeFromElement("font", teste))

PTML.SetAttributeValue("foreground", "red", teste)

local attrs = teste.Attributes
print(attrs["foreground"])

---
---
local redText = PTML.CreateElementReference("text", {foreground = "red", font = "italic"})
redText.Value = "HELLO WORLD!"

print(redText.Value)

local row = PTML.QueryElementById("row-1")
PTML.AppendChild(row, redText)