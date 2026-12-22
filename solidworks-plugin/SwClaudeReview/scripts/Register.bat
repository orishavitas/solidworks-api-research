@echo off
setlocal

set "REGASM=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe"
set "DLL=%~dp0..\bin\Release\SwClaudeReview.dll"

if not exist "%REGASM%" (
  echo RegAsm.exe was not found at "%REGASM%".
  exit /b 1
)

if not exist "%DLL%" (
  set "DLL=%~dp0..\bin\Debug\SwClaudeReview.dll"
)

if not exist "%DLL%" (
  echo SwClaudeReview.dll was not found. Build the project first.
  exit /b 1
)

"%REGASM%" /u /codebase "%DLL%"
"%REGASM%" /codebase "%DLL%"
if errorlevel 1 exit /b %errorlevel%
echo Registration complete. Run Register.ps1 as Administrator, then restart SOLIDWORKS.
endlocal
