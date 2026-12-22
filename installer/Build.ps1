# SPDX-License-Identifier: GPL-3.0-or-later
# Run from this plugin's checkout under Vencord/src/userplugins on Windows x64.
param([Parameter(Mandatory = $true)][string]$OutputDirectory, [string]$StockDirectory)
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

# Pin official standalone Vencord assets so plugin-only removal also works offline.
$stockHashes = @{
    'patcher.js' = '1B26D9BA0FE4CFCE0EEE4CE390832C9D2FD4404D2A051483E745EB1CB9218D5D'
    'patcher.js.LEGAL.txt' = 'B21F988EB9C00FA6E420A69070D76B9371760E329F0D22021279476C5B64212F'
    'patcher.js.map' = '5F651D7763CA965D5B9EBE72AE1CCF52D8C7B77EDBB135C86AFDF363DD49CAAF'
    'preload.js' = '9AAD4119B4FDE869350BE82503AB69D25758BA5AC13AFE57A3BAD447369FBCE6'
    'preload.js.map' = '5E734A3CBCC7BA614BCEBB4ACFC8D42B8F74C82A8FC2B4BCAFFD151DD8F51CED'
    'renderer.css' = '14F0F585B4F496178D9F704543B87868A1A7E8BC358516C5707937BBC2FED1B5'
    'renderer.css.map' = 'F502A22F590EB53D142A1CB84E64854D453979A4AC77CC35B1B52D4E6A383DDA'
    'renderer.js' = 'C01D4F0A18D9CBEB83CB3888403A0A2836E2FA15438D7C95D70C1AA93782DB2A'
    'renderer.js.LEGAL.txt' = '45EFF05ED5011021938F095940A157FF5FC21CE82BE518EAE3C835A7F017BCC7'
    'renderer.js.map' = 'EBEC55F48DFE5D66822C3A3C2F7B938FD4B8B077C8E5D21136347FCDE2F73CD5'
}
if (!$StockDirectory) {
    $StockDirectory = Join-Path $stage 'stock'
    [void][IO.Directory]::CreateDirectory($StockDirectory)
    foreach ($file in $stockHashes.Keys) {
        Invoke-WebRequest -UseBasicParsing "https://github.com/Vendicated/Vencord/releases/download/devbuild/$file" -OutFile (Join-Path $StockDirectory $file)
    }
}
foreach ($file in $stockHashes.Keys) {
    if ((Get-FileHash -LiteralPath (Join-Path $StockDirectory $file) -Algorithm SHA256).Hash -ne $stockHashes[$file]) {
        throw "Unexpected official build asset $file. Review upstream before changing the pinned revision."
    }
}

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
    $stockRenderer = [IO.File]::ReadAllText((Join-Path $StockDirectory 'renderer.js'))
    $core = [regex]::Matches($stockRenderer, 'folderName:"[^"]+",userPlugin:!1')
    if ($core.Count -eq 0) { throw 'Stock plugin inventory is unavailable.' }
    foreach ($m in $core) {
        if (!$renderer.Contains($m.Value)) { throw 'Missing a standard plugin.' }
    }
    if ([regex]::Matches($renderer, 'userPlugin:!0').Count -ne 1) { throw 'Unexpected userplugin inventory.' }
    Write-Host "Confirmed all $($core.Count) standard plugins in packaged build."
    $zip = [IO.Compression.ZipFile]::Open($archive, 'Create')
    try {
        foreach ($name in $files) {
            $path = Join-Path $vencord "dist\$name"
            if ([IO.File]::ReadAllText($path) -match '(?i)[a-z]:[\\/]+Users[\\/]+') {
                throw "Local user path found in $name"
            }
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $path, $name)
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $StockDirectory $name), "stock-$name")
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
& $compiler /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /warnaserror+ "/out:$exe" "/resource:$archive,payload.zip" "/resource:$PSScriptRoot\Languages.ini,Languages.ini" /r:System.IO.Compression.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll $meta (Join-Path $PSScriptRoot 'Setup.cs') (Join-Path $PSScriptRoot 'SetupWindow.cs')
if ($LASTEXITCODE -ne 0) { throw 'Setup compilation failed.' }
$info = New-Object Diagnostics.ProcessStartInfo
$info.FileName = $exe
$info.Arguments = '--self-test'
$info.UseShellExecute = $false
$info.CreateNoWindow = $true
$info.RedirectStandardError = $true
$info.EnvironmentVariables['TEMP'] = $out
$info.EnvironmentVariables['TMP'] = $out
$proc = [Diagnostics.Process]::Start($info)
$message = $proc.StandardError.ReadToEnd()
$proc.WaitForExit()
if ($proc.ExitCode -ne 0) { throw "Self-test failed. $message" }
Write-Host 'Setup passed eight languages, shutdown consent and scoped process checks, safe restore prompts, fresh install, update, profile preservation, plugin-only removal, stock reuse, custom-build protection and full restore.'
Get-FileHash $exe -Algorithm SHA256
