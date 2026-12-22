# build.ps1 - compile C# with Framework csc.exe (C# 5), x64, against the SolidWorks interops.
# Usage: build.ps1 <step.cs>[,<clash-check.cs>] [-Job <job>] [-Name <exe>] [-RedistDir <dir>] [-CscPath <csc>]
# Defaults: Job = folder of the first source, Name = first source file name.
param(
    [Parameter(Mandatory = $true, Position = 0)][string[]]$Source,
    [string]$Job = "",
    [string]$Name = "",
    [string]$RedistDir = "C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist",
    [string]$CscPath = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

# "powershell -File" passes a,b as one string, so split it here.
$files = @($Source | ForEach-Object { $_ -split "," } | Where-Object { $_ })
if (-not $files) { Write-Host "ERROR: no source files"; exit 2 }
if (-not $Name) { $Name = [IO.Path]::GetFileNameWithoutExtension($files[0]) }
if (-not $Job) {
    if (-not (Test-Path -LiteralPath $files[0])) { Write-Host "ERROR: not found: $($files[0])"; exit 2 }
    $Job = Split-Path -Leaf (Split-Path -Parent (Resolve-Path -LiteralPath $files[0]).Path)
}
$bin = Join-Path $root "stages\03_build\output\$Job\bin"
$dlls = @("SolidWorks.Interop.sldworks.dll", "SolidWorks.Interop.swconst.dll") |
    ForEach-Object { Join-Path $RedistDir $_ }

foreach ($p in @($CscPath) + $dlls + $files) {
    if (-not (Test-Path -LiteralPath $p)) { Write-Host "ERROR: not found: $p"; exit 2 }
}
New-Item -ItemType Directory -Force -Path $bin | Out-Null
$exe = Join-Path $bin "$Name.exe"
if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe -Force }

$cscArgs = @("/nologo", "/platform:x64", "/target:exe", "/out:$exe")
$cscArgs += $dlls | ForEach-Object { "/r:$_" }
$cscArgs += $files | ForEach-Object { (Resolve-Path -LiteralPath $_).Path }

& $CscPath $cscArgs
$code = $LASTEXITCODE
if ($code -ne 0) { Write-Host "BUILD FAILED (exit $code)"; exit $code }
$dlls | ForEach-Object { Copy-Item -LiteralPath $_ -Destination $bin -Force }
Write-Host "BUILD OK: $exe"
exit 0
