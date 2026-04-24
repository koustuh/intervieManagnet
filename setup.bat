@echo off
REM Interview Management System - Complete Setup Guide for Windows

echo.
echo ==========================================
echo Interview Management System Setup
echo ==========================================
echo.

REM Check prerequisites
echo Checking prerequisites...

where dotnet >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo Error: .NET SDK not found. Please install .NET 8 SDK.
    pause
    exit /b 1
)

where node >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo Error: Node.js not found. Please install Node.js 18+.
    pause
    exit /b 1
)

echo OK .NET SDK found
echo OK Node.js found
echo.

REM Backend setup
echo ==========================================
echo Setting up Backend...
echo ==========================================
cd InterviewManagement.Backend

echo Restoring dependencies...
call dotnet restore

echo Creating database...
call dotnet ef database update

echo.
echo Backend setup complete!
echo Backend will run on: https://localhost:5001
echo.

cd ..

REM Frontend setup
echo ==========================================
echo Setting up Frontend...
echo ==========================================
cd InterviewManagement.Frontend

echo Installing dependencies...
call npm install

echo.
echo Frontend setup complete!
echo Frontend will run on: http://localhost:3000
echo.

cd ..

echo ==========================================
echo Setup Complete!
echo ==========================================
echo.
echo To start the application:
echo.
echo 1. Backend (in InterviewManagement.Backend):
echo    dotnet run
echo.
echo 2. Frontend (in InterviewManagement.Frontend):
echo    npm run dev
echo.
echo Then open:
echo   - Frontend: http://localhost:3000
echo   - API Docs: https://localhost:5001/swagger
echo.
pause
