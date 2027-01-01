# Build from a Windows machine with .NET Framework 4.x. No Unity installation needed.
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$assets = Join-Path $PSScriptRoot '..\Assets'
$art = Join-Path $assets 'Resources\Art'
$output = New-Item -ItemType Directory -Force -Path (Join-Path $PSScriptRoot '..\..\output\BetchuGame')
$exe = Join-Path $output.FullName 'Betchu.exe'
$icon = Join-Path $output.FullName ('betchu-' + [Guid]::NewGuid().ToString('N') + '.ico')

# A high-resolution PNG icon directory, compiled into the executable.
Add-Type -AssemblyName System.Drawing
$original = [System.Drawing.Image]::FromFile((Join-Path $art 'starlight_baby_idle.png'))
$bitmap = [System.Drawing.Bitmap]::new(256,256)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$stream = [System.IO.MemoryStream]::new()
try {
    $graphics.InterpolationMode = 'HighQualityBicubic'
    $graphics.DrawImage($original,-35,-37,326,326)
    $bitmap.Save($stream,[System.Drawing.Imaging.ImageFormat]::Png)
    $header = [byte[]](0,0,1,0,1,0,0,0,0,0,1,0,32,0)
    $length = [System.BitConverter]::GetBytes([int]$stream.Length)
    $offset = [System.BitConverter]::GetBytes([int]22)
    [System.IO.File]::WriteAllBytes($icon, ($header + $length + $offset + $stream.ToArray()))
} finally {
    $graphics.Dispose()
    $original.Dispose()
    $bitmap.Dispose()
    $stream.Dispose()
}

try {
    $options = @('/nologo','/target:winexe','/main:Betchu.Desktop','/optimize+','/codepage:65001',
        '/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Xml.dll',"/win32icon:$icon","/out:$exe")
    foreach ($file in Get-ChildItem -LiteralPath $art -Filter '*.png' -File) {
        if ($file.Name -eq 'logo.png') { continue }
        $options += "/resource:$($file.FullName),$($file.Name)"
    }
    foreach ($name in 'Cafe24Ssurround.ttf','Stars-Regular.ttf') {
        $font = Join-Path $assets "Resources\Fonts\$name"
        $options += "/resource:$font,$name"
    }
    $license = Join-Path $assets 'StreamingAssets\Licenses\Cafe24Ssurround-OFL.txt'
    $options += "/resource:$license,Cafe24Ssurround-OFL.txt"
    $options += Join-Path $PSScriptRoot 'Desktop.cs'
    foreach ($file in Get-ChildItem -LiteralPath (Join-Path $assets 'Scripts') -Filter '*.cs' -File) {
        if ($file.Name -ne 'UnityBetchu.cs') { $options += $file.FullName }
    }
    & $compiler @options
    if ($LASTEXITCODE -ne 0) { throw 'Betchu desktop compilation failed.' }
    Copy-Item -LiteralPath $license -Destination $output.FullName
    Write-Output $exe
} finally {
    Remove-Item -LiteralPath $icon
}
