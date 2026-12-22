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
  echo SwClaudeReview.dll was not found. Nothing to unregister with RegAsm.
  exit /b 1
)

"%REGASM%" /u /codebase "%DLL%"
if errorlevel 1 exit /b %errorlevel%
echo RegAsm unregistration complete.
endlocal
