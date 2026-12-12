function fat(x)
    if (x == 0) then
        return 1
    else
        return x * fat(x - 1)
    end
end

local num = 5

local label = PTML.GetElementByName("text")
label.value = "O Fatorial de " .. tostring(num) .. " é: "

local outputable = PTML.GetElementById("output")
local Fat = fat(num)
outputable.value = tostring(Fat)