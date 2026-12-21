$ErrorActionPreference = "Stop"

$pluginRoot = $PSScriptRoot
$vencordRoot = [System.IO.Path]::GetFullPath((Join-Path $pluginRoot "..\..\.."))

if (-not (Test-Path -LiteralPath (Join-Path $vencordRoot "package.json"))) {
    throw "Could not find the Vencord checkout above this plugin folder."
}

$discordProcesses = Get-Process -Name Discord -ErrorAction SilentlyContinue
if ($discordProcesses) {
    throw "Fully quit Discord from the system tray before updating or injecting Vencord."
}

$gitCommand = Get-Command git.exe -ErrorAction SilentlyContinue
if ($gitCommand) {
    $git = $gitCommand.Source
} else {
    $git = Join-Path $env:ProgramFiles "Git\cmd\git.exe"
}
if (-not (Test-Path -LiteralPath $git)) {
    throw "Git for Windows was not found."
}

$pnpmCommand = Get-Command pnpm.cmd -ErrorAction SilentlyContinue
if ($pnpmCommand) {
    $pnpm = $pnpmCommand.Source
} else {
    $pnpm = Join-Path $env:APPDATA "npm\pnpm.cmd"
}
if (-not (Test-Path -LiteralPath $pnpm)) {
    throw "pnpm.cmd was not found. Install the pnpm version declared by Vencord's package.json."
}

function Invoke-CheckedCommand {
    param(
        [Parameter(Mandatory = $true)][string]$Executable,
        [Parameter(Mandatory = $true)][string[]]$Arguments,
        [Parameter(Mandatory = $true)][string]$WorkingDirectory
    )

    Push-Location -LiteralPath $WorkingDirectory
    try {
        & $Executable @Arguments
        if ($LASTEXITCODE -ne 0) {
            throw "Command failed with exit code ${LASTEXITCODE}: $Executable $($Arguments -join ' ')"
        }
    } finally {
        Pop-Location
    }
}

Invoke-CheckedCommand -Executable $git -Arguments @("pull", "--ff-only") -WorkingDirectory $pluginRoot
Invoke-CheckedCommand -Executable $git -Arguments @("pull", "--ff-only") -WorkingDirectory $vencordRoot
Invoke-CheckedCommand -Executable $pnpm -Arguments @("install", "--frozen-lockfile") -WorkingDirectory $vencordRoot
Invoke-CheckedCommand -Executable $pnpm -Arguments @("build") -WorkingDirectory $vencordRoot
Invoke-CheckedCommand -Executable $pnpm -Arguments @("inject") -WorkingDirectory $vencordRoot

Write-Host "Vencord and VcChatNotifier are updated. Complete any installer prompts, then start Discord."
