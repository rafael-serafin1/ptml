-- Project information
local projectName = "Portable Terminal Markup Language"
local projectVersion = "0.1.0"
local projectStatus = "Operational"

-- Task information
local completedTasks = 7
local totalTasks = 10
local percentage = (completedTasks / totalTasks) * 100

-- Retrieve DOM elements
local nameElement = PTML.FindById("project-name")
local versionElement = PTML.FindById("project-version")
local statusElement = PTML.FindById("project-status")
local countElement = PTML.FindById("task-count")
local percentageElement = PTML.FindById("task-percentage")
local resultElement = PTML.FindById("execution-result")

-- Update DOM
if nameElement ~= nil then
    nameElement.value = projectName
end
if versionElement ~= nil then
    versionElement.value = projectVersion
end
if statusElement ~= nil then
    statusElement.value = projectStatus
end
if countElement ~= nil then
    countElement.value = completedTasks .. " / " .. totalTasks
end
if percentageElement ~= nil then
    percentageElement.value = percentage .. "%"
end
if resultElement ~= nil then
    resultElement.value = "Dashboard initialized successfully."
end

print("PTML Dashboard initialized!")