-- Project information
local projectName = "Portable Terminal Markup Language"
local projectVersion = "0.1.0"
local projectStatus = "Operational"

-- Task information
local completedTasks = 7
local totalTasks = 10
local percentage = (completedTasks / totalTasks) * 100

-- Retrieve DOM elements
local nameElement       = PTML.QueryElementById("project-name")
local versionElement    = PTML.QueryElementById("project-version")
local statusElement     = PTML.QueryElementById("project-status")
local countElement      = PTML.QueryElementById("task-count")
local percentageElement = PTML.QueryElementById("task-percentage")
local resultElement     = PTML.QueryElementById("execution-result")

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