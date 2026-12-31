# SPDX-License-Identifier: GPL-3.0-or-later
# Windows x64 packaging. Inputs are pinned stock release files and the two
# audited Windows bundles produced by .github/workflows/compatibility.yml.
param(
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [Parameter(Mandatory = $true)][string]$BuildDirectory,
    [Parameter(Mandatory = $true)][string]$StockDirectory,
    [string]$PreviousStockDirectory,
    [ValidatePattern('^[0-9a-f]{40}$')][string]$FeedCommit,
    [string]$StockManifest,
    [string]$InstallerCli
)
$ErrorActionPreference = 'Stop'
$plugin = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$out = [IO.Path]::GetFullPath($OutputDirectory)
$current = '39263b01c71bc93d0c31dab5df4d28dfc99f29aa'
$previous = '69557744dcd57933f60172bb725d8967eb2b1b9f'
$cliHash = '289B1EE0131F7FC07F335B00113C5A88086E0F6039670F068F0580257A18AD48'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$entry = & git.exe -C $plugin hash-object index.tsx
if ($LASTEXITCODE -ne 0 -or !$entry) { throw 'Unable to identify plugin entry point.' }
if ($out.StartsWith($plugin + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Package outside the repository.' }
[void][IO.Directory]::CreateDirectory($out)
$stage = Join-Path $out ('stage-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($stage)
if (!$InstallerCli) {
    $InstallerCli = Join-Path $stage 'VencordInstallerCli.exe'
    Invoke-WebRequest -UseBasicParsing 'https://github.com/Vencord/Installer/releases/download/v1.6.1/VencordInstallerCli.exe' -OutFile $InstallerCli
}
if ((Get-FileHash -LiteralPath $InstallerCli -Algorithm SHA256).Hash -ne $cliHash) { throw 'Unexpected Vencord Installer hash.' }
$previousHashes = @{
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
$currentHashes = @{
    'patcher.js' = '99672DB54EB91D9C62D44BFBDD2199028D3946F20B1ECDE421E154612ABCEA0D'
    'patcher.js.LEGAL.txt' = 'B21F988EB9C00FA6E420A69070D76B9371760E329F0D22021279476C5B64212F'
    'patcher.js.map' = 'DEDA6185649499BD34E61B37D5DFB873A09CDC94CBFEE436BF993D0477D76B3B'
    'preload.js' = 'A896E3A4F5856DFCA1C6748E7D055A9F8B35DD0BF42873AC15C4D61C2D8D79A5'
    'preload.js.map' = '5E734A3CBCC7BA614BCEBB4ACFC8D42B8F74C82A8FC2B4BCAFFD151DD8F51CED'
    'renderer.css' = '87730DAD166AA2763DC2EA185E817144FCD0318CC62878589B622B94C2CA530B'
    'renderer.css.map' = '9D77176A21B63CD4AE52DB2520619DACD70634311B9166B7BEB443C1D0FE5529'
    'renderer.js' = '9AE572AC7796EA927CA1DAE9982A6C8D63A6F9E47FEEADEEEF4581429D47FB96'
    'renderer.js.LEGAL.txt' = '45EFF05ED5011021938F095940A157FF5FC21CE82BE518EAE3C835A7F017BCC7'
    'renderer.js.map' = '5491CAB1725E4E20D6D152B5DD3824CC05C71D8438D3D7238A1ADC6B2BB4330D'
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
function New-VerifiedBundle([string]$revision, [string]$stock, [hashtable]$hashes, [string]$archive) {
    $built = Join-Path $BuildDirectory "vc-$revision"
    $meta = Get-Content -Raw -LiteralPath (Join-Path $built 'build-info.json') | ConvertFrom-Json
    if ($meta.source -ne $revision -or $meta.entry -ne $entry) {throw 'Bundle sources differ from the expected Vencord or plugin revision.'}
    foreach ($file in $hashes.Keys) {
        if ((Get-FileHash -LiteralPath (Join-Path $stock $file) -Algorithm SHA256).Hash -ne $hashes[$file]) {
            throw "Stock file $file does not match $revision."
        }
    }
    foreach ($name in 'patcher.js', 'renderer.js') {
        if ((Get-Content -LiteralPath (Join-Path $stock $name) -TotalCount 1) -ne "// Vencord $($revision.Substring(0, 7))") {
            throw "Stock file does not match the release header for $revision."
        }
    }
    $renderer = [IO.File]::ReadAllText((Join-Path $built 'renderer.js'))
    if (!$renderer.Contains("Vencord $revision") -or !$renderer.Contains('Updater Disabled: true') -or
        !$renderer.Contains("Skip the chat I'm reading") -or $renderer -notmatch 'name:"VcChatNotifier",enabledByDefault:(true|!0)') {
        throw 'Missing plugin or incorrect build flags.'
    }
    $stockRenderer = [IO.File]::ReadAllText((Join-Path $stock 'renderer.js'))
    $core = [regex]::Matches($stockRenderer, 'folderName:"[^"]+",userPlugin:!1')
    if ($core.Count -eq 0 -or [regex]::Matches($renderer, 'userPlugin:!1').Count -ne $core.Count) {
        throw 'Unexpected plugin inventory.'
    }
    foreach ($m in $core) {
        if (!$renderer.Contains($m.Value)) { throw 'Missing a standard plugin.' }
    }
    if ([regex]::Matches($renderer, 'userPlugin:!0').Count -ne 1) { throw 'Unexpected userplugin inventory.' }
    Write-Host "Verified $($core.Count) stock plugins in $revision"
    $zip = [IO.Compression.ZipFile]::Open($archive, 'Create')
    try {
        foreach ($name in ($hashes.Keys | Sort-Object)) {
            $path = Join-Path $built $name
            if ([IO.File]::ReadAllText($path) -match '(?i)[a-z]:[\\/]+Users[\\/]+') { throw "User path in $name." }
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $path, $name)
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $stock $name), "stock-$name")
        }
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $plugin 'LICENSE'), 'LICENSE')
    } finally { $zip.Dispose() }
}

$archive = Join-Path $stage 'payload.zip'
$legacy = Join-Path $stage 'previous.zip'
if ($FeedCommit) {
    # Only the ZIP is published. The temporary EXE runs the same isolated loader
    # tests as the desktop installer with the incoming revision as its fixture.
    $manifest = Get-Content -LiteralPath $StockManifest -Raw | ConvertFrom-Json
    $short = $FeedCommit.Substring(0, 7)
    if ($manifest.tag_name -cne 'devbuild' -or $manifest.name -cne "DevBuild $short") { throw 'Unexpected upstream release.' }
    $hashes = @{}
    foreach ($name in $currentHashes.Keys) {
        $assets = @($manifest.assets | Where-Object { $_.name -ceq $name })
        if ($assets.Count -ne 1 -or $assets[0].digest -cnotmatch '^sha256:([0-9a-f]{64})$') { throw "Missing digest for $name" }
        $hashes[$name] = $Matches[1]
    }
    New-VerifiedBundle $FeedCommit $StockDirectory $hashes $archive
    $legacy = $archive
} else {
    if (!$PreviousStockDirectory) { throw 'Provide the previous stock directory.' }
    New-VerifiedBundle $current $StockDirectory $currentHashes $archive
    New-VerifiedBundle $previous $PreviousStockDirectory $previousHashes $legacy
}
$exe = Join-Path $out 'VcChatNotifier-Setup.exe'
$legacyHash = (Get-FileHash $legacy -Algorithm SHA256).Hash
$hash = (Get-FileHash $archive -Algorithm SHA256).Hash
$meta = Join-Path $stage 'Package.cs'
[IO.File]::WriteAllText($meta, ('internal static class Package { internal const string Hash = "' + $hash + '"; internal const string Previous = "' + $legacyHash + '"; }'))
& $compiler /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /warnaserror+ "/out:$exe" "/resource:$InstallerCli,VencordInstallerCli.exe" "/resource:$archive,payload.zip" "/resource:$legacy,previous.zip" "/resource:$PSScriptRoot\Languages.ini,Languages.ini" /r:System.Net.Http.dll /r:System.Runtime.Serialization.dll /r:System.IO.Compression.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll $meta (Join-Path $PSScriptRoot 'Setup.cs') (Join-Path $PSScriptRoot 'SetupWindow.cs') (Join-Path $PSScriptRoot 'Feed.cs')
if ($LASTEXITCODE -ne 0) { throw 'Setup compilation failed.' }
$info = New-Object Diagnostics.ProcessStartInfo
$info.FileName = $exe
$info.Arguments = if ($FeedCommit) { "--self-test-feed $short" } else { '--self-test' }
$info.UseShellExecute = $false
$info.CreateNoWindow = $true
$info.RedirectStandardError = $true
$info.EnvironmentVariables['TEMP'] = $out
$info.EnvironmentVariables['TMP'] = $out
$proc = [Diagnostics.Process]::Start($info)
$message = $proc.StandardError.ReadToEnd()
$proc.WaitForExit()
if ($proc.ExitCode -ne 0) { throw "Self-test failed. $message" }
if ($FeedCommit) {
    Copy-Item -LiteralPath $archive -Destination (Join-Path $out "vc-$short.zip")
    Write-Host "Isolated compatibility cycle passed for $FeedCommit"
    return
}
Write-Host 'Setup passed both Vencord revisions, eight languages, shutdown consent and scoped process checks, safe restore prompts, fresh install, update, profile preservation, plugin-only removal, stock reuse, custom-build protection and full restore.'
Get-FileHash $exe -Algorithm SHA256
