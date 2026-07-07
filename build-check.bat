@echo off
cd /d "%~dp0"
dotnet restore EnterpriseAIPlatform.sln
dotnet build EnterpriseAIPlatform.sln
pause
