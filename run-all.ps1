# Script khởi chạy đồng thời Backend API (5080) và Frontend MVC (5180)
Write-Host "======================================================" -ForegroundColor Cyan
Write-Host " KHOI DONG HE THONG WEBSITE BAN LAPTOP (.NET 8)       " -ForegroundColor Cyan
Write-Host " - Backend API & Swagger : http://localhost:5080/swagger" -ForegroundColor Yellow
Write-Host " - Frontend Website MVC  : http://localhost:5180" -ForegroundColor Green
Write-Host "======================================================" -ForegroundColor Cyan

$root = Split-Path -Parent $MyInvocation.MyCommand.Path

Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location '$root'; dotnet run --project src/LaptopStore.Api --urls http://localhost:5080"
Start-Sleep -Seconds 2
Start-Process powershell -ArgumentList "-NoExit", "-Command", "Set-Location '$root'; dotnet run --project src/LaptopStore.Web --urls http://localhost:5180"

Write-Host "Da mo 2 cua so Terminal cho Backend API va Frontend Web!" -ForegroundColor Green
