# compile-check.ps1 - compile every ```csharp block under kb/ and write kb/_meta/compile-report.md.
# Never modifies KB cards. Nothing is executed; blocks are compiled as libraries in a temp folder.
# Usage: compile-check.ps1 [-Roslyn] [-RoslynPath <csc.exe>] [-RedistDir <dir>] [-CscPath <csc>]
param(
    [switch]$Roslyn,
    [string]$RoslynPath = "",
    [string]$RedistDir = "C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist",
    [string]$CscPath = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$kb = Join-Path $root "kb"
$report = Join-Path $kb "_meta\compile-report.md"

if (-not (Test-Path -LiteralPath $kb)) { Write-Host "ERROR: no kb folder at $kb"; exit 2 }
if (-not (Test-Path -LiteralPath $CscPath)) { Write-Host "ERROR: csc not found: $CscPath"; exit 2 }

$refs = @()
foreach ($n in "sldworks", "swconst", "swpublished") {
    $p = Join-Path $RedistDir "SolidWorks.Interop.$n.dll"
    if (Test-Path -LiteralPath $p) { $refs += "/r:$p" }
    elseif ($n -ne "swpublished") { Write-Host "ERROR: not found: $p"; exit 2 }
}

if ($Roslyn -and -not $RoslynPath) {
    foreach ($base in $env:ProgramFiles, ${env:ProgramFiles(x86)}) {
        if (-not $base) { continue }
        $hit = Get-ChildItem -Path "$base\Microsoft Visual Studio\*\*\MSBuild\*\Bin\Roslyn\csc.exe" -ErrorAction SilentlyContinue |
            Select-Object -First 1
        if ($hit) { $RoslynPath = $hit.FullName; break }
    }
    if (-not $RoslynPath) { Write-Host "WARNING: Roslyn csc.exe not found; skipping" }
}

$defaultUsings = @(
    "using System;", "using System.IO;", "using System.Linq;", "using System.Text;",
    "using System.Collections.Generic;", "using System.Runtime.InteropServices;",
    "using SolidWorks.Interop.sldworks;", "using SolidWorks.Interop.swconst;")
if ($refs -match "swpublished") { $defaultUsings += "using SolidWorks.Interop.swpublished;" }

# Common variable names that fragments assume exist. Locals in a fragment may shadow them.
$fields = "static SldWorks swApp; static IModelDoc2 swModel, swDoc; static IPartDoc swPart; " +
    "static IAssemblyDoc swAssy, swAssembly; static IDrawingDoc swDraw, swDrawing; " +
    "static IFeature swFeat, swFeature; static IComponent2 swComp; static IModelDocExtension swExt; " +
    "static ISketchManager swSketchMgr; static IFeatureManager swFeatMgr; static ISelectionMgr swSelMgr;"

function Get-Candidates([string]$code) {
    $usingRx = '^\s*using\s+(static\s+)?[A-Za-z_][\w\.]*(\s*=\s*[\w\.<>]+)?\s*;\s*$'
    $lines = $code -split "`r?`n"
    $usings = @($lines | Where-Object { $_ -match $usingRx } | ForEach-Object { $_.Trim() })
    $body = (@($lines | Where-Object { $_ -notmatch $usingRx }) -join "`n")
    $head = (@($defaultUsings + $usings) | Select-Object -Unique) -join "`n"

    $asIs = @{ Name = "as-is"; Text = "$head`n$body" }
    $members = @{ Name = "class"; Text = "$head`npublic class KbHarness {`n$fields`n$body`n}" }
    $stmts = @{ Name = "method"; Text = "$head`npublic class KbHarness {`n$fields`nvoid Run() {`n$body`n}`n}" }

    if ($body -cmatch '(?m)^(\[[^\]]*\]\s*)*((public|internal|static|partial|sealed|abstract)\s+)*(class|struct|interface|enum|namespace)\s') {
        return @($asIs)
    }
    if ($body -cmatch '(?m)^\s*(public|private|protected|internal|static)\s') { return @($members, $stmts) }
    return @($stmts, $members)
}

function Test-Block($candidates, [string]$compiler, [string[]]$extra, [string]$tmp) {
    $first = ""
    foreach ($c in $candidates) {
        $src = Join-Path $tmp "block.cs"
        [IO.File]::WriteAllText($src, $c.Text, (New-Object Text.UTF8Encoding($true)))
        $a = @("/nologo", "/target:library", "/out:$(Join-Path $tmp 'block.dll')") + $extra + $refs + $src
        $ErrorActionPreference = "Continue"
        $out = & $compiler $a 2>&1 | ForEach-Object { "$_" }
        $code = $LASTEXITCODE
        $ErrorActionPreference = "Stop"
        if ($code -eq 0) { return @{ Result = "pass ($($c.Name))"; Error = "" } }
        if (-not $first) {
            $first = $out | Where-Object { $_ -match "error CS\d+" } | Select-Object -First 1
            if (-not $first) { $first = "exit $code" }
            $first = ($first -replace '^.*?(error CS\d+)', '$1') -replace '\|', '\|'
        }
    }
    return @{ Result = "FAIL"; Error = $first }
}

$tmp = Join-Path ([IO.Path]::GetTempPath()) ("kbcheck_" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tmp | Out-Null
$rows = @(); $total = 0; $pass5 = 0; $passR = 0
try {
    $metaDir = Join-Path $kb "_meta"
    $files = Get-ChildItem -LiteralPath $kb -Recurse -Filter *.md |
        Where-Object { -not $_.FullName.StartsWith($metaDir + [IO.Path]::DirectorySeparatorChar) } |
        Sort-Object FullName
    foreach ($f in $files) {
        $text = [IO.File]::ReadAllText($f.FullName)
        $blocks = [regex]::Matches($text, '(?ms)^[ \t]*```(?:csharp|cs|c#)[ \t]*\r?\n(.*?)^[ \t]*```')
        $rel = $f.FullName.Substring($root.Length + 1) -replace '\\', '/'
        $i = 0
        foreach ($m in $blocks) {
            $i++; $total++
            $cands = @(Get-Candidates $m.Groups[1].Value)
            $r5 = Test-Block $cands $CscPath @() $tmp
            if ($r5.Result -ne "FAIL") { $pass5++ }
            $rr = @{ Result = "n/a"; Error = "" }
            if ($RoslynPath) {
                $rr = Test-Block $cands $RoslynPath @("/langversion:latest") $tmp
                if ($rr.Result -ne "FAIL") { $passR++ }
            }
            $rows += "| $rel | $i | $($r5.Result) | $($r5.Error) | $($rr.Result) | $($rr.Error) |"
        }
    }
}
finally { Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue }

$rSummary = "not run"
if ($RoslynPath) { $rSummary = "$passR / $total" }
$out = @(
    "# Compile report", "",
    "Generated $(Get-Date -Format 'yyyy-MM-dd HH:mm') by _tools/compile-check.ps1.", "",
    "- C# 5 pass: $pass5 / $total", "- Roslyn pass: $rSummary",
    "- A pass means it compiles against the interops (possibly inside a harness that declares common variables). It does not mean it runs or is correct.",
    "- A FAIL on a fragment can come from the wrapping; read the error before editing a card.", "",
    "| File | Block | csc5 | csc5 first error | Roslyn | Roslyn first error |",
    "|---|---|---|---|---|---|") + $rows
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $report) | Out-Null
[IO.File]::WriteAllLines($report, [string[]]$out, (New-Object Text.UTF8Encoding($false)))
Write-Host "C# 5: $pass5 / $total pass. Roslyn: $rSummary. Report: $report"
exit 0
