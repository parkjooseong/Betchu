# Windows, .NET Framework 4.x. Runs without opening a window or reading player saves.
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$workspace = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$scripts = Join-Path $workspace 'unity\Assets\Scripts'
$art = Join-Path $workspace 'unity\Assets\Resources\Art'
$out = Join-Path $workspace 'output\UnityChecks'
$scratch = Join-Path ([System.IO.Path]::GetTempPath()) ('BetchuChecks-' + [Guid]::NewGuid().ToString('N'))
[void][System.IO.Directory]::CreateDirectory($scratch)
$rulesExe = Join-Path $scratch 'RulesCheck.exe'
$uiExe = Join-Path $scratch 'PlayCheck.exe'
$flags = @('/nologo', '/langversion:5', '/codepage:65001', '/optimize+', '/target:exe')

& $compiler @flags "/out:$rulesExe" (Join-Path $scripts 'Rules.cs') (Join-Path $scripts 'Gear.cs') (Join-Path $PSScriptRoot 'RulesCheck.cs')
if ($LASTEXITCODE -ne 0) { throw 'Could not compile the rules tests.' }
& $rulesExe
if ($LASTEXITCODE -ne 0) { throw 'Betchu rules checks failed.' }

$argsUI = @('/main:Betchu.PlayCheck', "/out:$uiExe", '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll', '/r:System.Xml.dll')
foreach ($image in Get-ChildItem -LiteralPath $art -File -Filter '*.png') {
    if ($image.Name -eq 'logo.png') { continue }
    $argsUI += "/resource:$($image.FullName),$($image.Name)"
}
foreach ($font in Get-ChildItem -LiteralPath (Join-Path $workspace 'unity\Assets\Resources\Fonts') -File -Filter '*.ttf') {
    $argsUI += "/resource:$($font.FullName),$($font.Name)"
}
foreach ($source in Get-ChildItem -LiteralPath $scripts -File -Filter '*.cs') {
    if ($source.Name -ne 'UnityBetchu.cs') { $argsUI += $source.FullName }
}
$argsUI += Join-Path $workspace 'unity\Desktop\Desktop.cs'
$argsUI += Join-Path $PSScriptRoot 'PlayCheck.cs'
& $compiler @flags @argsUI
if ($LASTEXITCODE -ne 0) { throw 'Could not compile the play tests.' }
& $uiExe $out
if ($LASTEXITCODE -ne 0) { throw 'Betchu play checks failed.' }
Remove-Item -LiteralPath $rulesExe, $uiExe
[System.IO.Directory]::Delete($scratch)
Write-Output "Screenshots: $out"
