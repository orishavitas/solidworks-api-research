$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$logPath = Join-Path $scriptDir "register-admin.log"

Start-Transcript -Path $logPath -Force | Out-Null
try {
    & (Join-Path $scriptDir "Register.bat")
    if ($LASTEXITCODE -ne 0) {
        throw "Register.bat failed with exit code $LASTEXITCODE"
    }

    & (Join-Path $scriptDir "Register.ps1")
    Write-Host "Admin registration completed."
}
finally {
    Stop-Transcript | Out-Null
}
