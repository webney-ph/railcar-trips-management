# RailCar Trips - Restart Script
# This script stops running instances and restarts both projects

Write-Host "Restarting RailCar Trips Management System..." -ForegroundColor Green
Write-Host ""

# Stop all dotnet processes running from this solution
Write-Host "Stopping existing instances..." -ForegroundColor Yellow
Get-Process | Where-Object {$_.ProcessName -eq "dotnet" -and $_.Path -like "*\dotnet.exe"} | ForEach-Object {
    try {
        $_ | Stop-Process -Force -ErrorAction SilentlyContinue
    } catch {}
}

Start-Sleep -Seconds 2

# Rebuild the solution
Write-Host "Building solution..." -ForegroundColor Cyan
cd 'e:\playground\AltaGas Test\RailCar'
dotnet build

Write-Host ""
Write-Host "Starting applications..." -ForegroundColor Green

# Start API in a new window
Write-Host "Starting API on https://localhost:7001..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'e:\playground\AltaGas Test\RailCar\Railcar.API'; dotnet run --launch-profile https"

# Wait for API to start
Start-Sleep -Seconds 5

# Start Web in a new window
Write-Host "Starting Web App on https://localhost:5001..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'e:\playground\AltaGas Test\RailCar\RailCar.Web'; dotnet run --launch-profile https"

Write-Host ""
Write-Host "Applications restarted successfully!" -ForegroundColor Green
Write-Host "API: https://localhost:7001" -ForegroundColor Yellow
Write-Host "Web: https://localhost:5001" -ForegroundColor Yellow
Write-Host ""
