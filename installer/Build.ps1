# SPDX-License-Identifier: GPL-3.0-or-later
# Run from this plugin's checkout under Vencord/src/userplugins on Windows x64.
param([Parameter(Mandatory = $true)][string]$OutputDirectory)
$ErrorActionPreference = 'Stop'
$plugin = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$vencord = [IO.Path]::GetFullPath((Join-Path $plugin '..\..\..'))
$out = [IO.Path]::GetFullPath($OutputDirectory)
$upstream = '69557744dcd57933f60172bb725d8967eb2b1b9f'
$cliHash = '289B1EE0131F7FC07F335B00113C5A88086E0F6039670F068F0580257A18AD48'
$cli = Join-Path $vencord 'dist\Installer\VencordInstallerCli.exe'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$pnpm = (Get-Command pnpm.cmd -ErrorAction Stop).Source
$git = (Get-Command git.exe -ErrorAction Stop).Source
if ((& $git -C $vencord rev-parse HEAD) -ne $upstream) { throw 'Unexpected Vencord revision.' }
$changes = & $git -C $vencord status --porcelain --untracked-files=no
if ($LASTEXITCODE -ne 0 -or $changes) { throw 'Use an unmodified Vencord checkout.' }
$plugins = @(Get-ChildItem -LiteralPath (Join-Path $vencord 'src\userplugins') -Force)
if ($plugins.Count -ne 1 -or $plugins[0].FullName -ne $plugin) { throw 'Only vcChatNotifier may be present.' }
if ($out.StartsWith($vencord + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Choose an output folder outside the Vencord tree.'
}
[void][IO.Directory]::CreateDirectory($out)
$stage = Join-Path $out ('stage-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($stage)
if (!(Test-Path -LiteralPath $cli)) {
    $cli = Join-Path $stage 'VencordInstallerCli.exe'
    Invoke-WebRequest -UseBasicParsing 'https://github.com/Vencord/Installer/releases/download/v1.6.1/VencordInstallerCli.exe' -OutFile $cli
}
if ((Get-FileHash $cli -Algorithm SHA256).Hash -ne $cliHash) { throw 'Unexpected Vencord Installer hash.' }

Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = Join-Path $stage 'payload.zip'
$exe = Join-Path $out 'VcChatNotifier-Setup.exe'
$oldRemote = $env:VENCORD_REMOTE
$oldHash = $env:VENCORD_HASH
Push-Location $vencord
try {
    $env:VENCORD_REMOTE = 'Vendicated/Vencord'
    $env:VENCORD_HASH = $upstream.Substring(0, 8)
    & $pnpm build --disable-updater
    if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }
    $renderer = [IO.File]::ReadAllText((Join-Path $vencord 'dist\renderer.js'))
    if (!$renderer.Contains('Updater Disabled: true') -or !$renderer.Contains('Skip the chat I''m reading') -or
        $renderer -notmatch 'name:"VcChatNotifier",enabledByDefault:(true|!0)') {
        throw 'Expected the bundled VcChatNotifier build with the source updater disabled.'
    }
    $files = @('patcher.js','patcher.js.map','patcher.js.LEGAL.txt','preload.js','preload.js.map',
        'renderer.js','renderer.js.map','renderer.js.LEGAL.txt','renderer.css','renderer.css.map')
    $zip = [IO.Compression.ZipFile]::Open($archive, 'Create')
    try {
        foreach ($name in $files) {
            $path = Join-Path $vencord "dist\$name"
            if ([IO.File]::ReadAllText($path) -match '(?i)[a-z]:[\\/]+Users[\\/]+') {
                throw "Local user path found in $name"
            }
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $path, $name)
        }
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $cli, 'VencordInstallerCli.exe')
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $plugin 'LICENSE'), 'LICENSE')
    } finally { $zip.Dispose() }
} finally {
    $env:VENCORD_REMOTE = $oldRemote
    $env:VENCORD_HASH = $oldHash
    try {
        & $pnpm build
        if ($LASTEXITCODE -ne 0) { throw 'Restoring the normal source build failed.' }
    } finally { Pop-Location }
}
$hash = (Get-FileHash $archive -Algorithm SHA256).Hash
$meta = Join-Path $stage 'Package.cs'
[IO.File]::WriteAllText($meta, ('internal static class Package { internal const string Hash = "' + $hash + '"; }'))
& $compiler /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /warnaserror+ "/out:$exe" "/resource:$archive,payload.zip" /r:System.IO.Compression.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll $meta (Join-Path $PSScriptRoot 'Setup.cs')
if ($LASTEXITCODE -ne 0) { throw 'Setup compilation failed.' }
$info = New-Object Diagnostics.ProcessStartInfo
$info.FileName = $exe
$info.Arguments = '--self-test'
$info.UseShellExecute = $false
$info.CreateNoWindow = $true
$info.RedirectStandardError = $true
$info.EnvironmentVariables['TEMP'] = $stage
$info.EnvironmentVariables['TMP'] = $stage
$proc = [Diagnostics.Process]::Start($info)
$message = $proc.StandardError.ReadToEnd()
$proc.WaitForExit()
if ($proc.ExitCode -ne 0) { throw "Self-test failed. $message" }
Write-Host 'Setup passed install, repeat install, backup and restore on the isolated fixture.'
Get-FileHash $exe -Algorithm SHA256
