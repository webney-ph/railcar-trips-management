# RailCar Trips - Start Script
# This script starts both the API and Web projects

Write-Host "Starting RailCar Trips Management System..." -ForegroundColor Green
Write-Host ""

# Start API in a new window
Write-Host "Starting API on https://localhost:7001..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'e:\playground\AltaGas Test\RailCar\Railcar.API'; dotnet run --launch-profile https"

# Wait a bit for API to start
Start-Sleep -Seconds 5

# Start Web in a new window
Write-Host "Starting Web App on https://localhost:5001..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'e:\playground\AltaGas Test\RailCar\RailCar.Web'; dotnet run --launch-profile https"

Write-Host ""
Write-Host "Both applications are starting..." -ForegroundColor Green
Write-Host "API: https://localhost:7001" -ForegroundColor Yellow
Write-Host "Web: https://localhost:5001" -ForegroundColor Yellow
Write-Host ""
Write-Host "The browser should open automatically. If not, navigate to https://localhost:5001" -ForegroundColor White
Write-Host "Press any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
