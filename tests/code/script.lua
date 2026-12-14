function fat(x)
    if (x == 0) then
        return 1
    else
        return x * fat(x - 1)
    end
end

local num = 5

local label = PTML.QueryElementByName("text")
label.value = "O Fatorial de " .. tostring(num) .. " é: "

local outputable = PTML.QueryElementById("output")
local Fat = fat(num)
outputable.value = tostring(Fat)


local teste = PTML.QueryElementById("TESTE")

local parente = PTML.GetParent(teste)
local childs  = PTML.GetChildren(teste)

teste.value = "Node ID: " .. tostring(teste.NodeId) .. " | Id: " .. teste.id .. " | Kind: " .. teste.kind .. " | Parente: " .. tostring(parente.kind)
print(PTML.FindAttributeFromElement("font", teste))