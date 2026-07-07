@echo off
title Enterprise AI Platform v3.0
cd /d "%~dp0src\EnterpriseAI.Api"
echo Starting Enterprise AI Platform v3.0 Phase 3 Production Edition...
start "" "http://localhost:5077"
dotnet run --urls http://localhost:5077
pause
