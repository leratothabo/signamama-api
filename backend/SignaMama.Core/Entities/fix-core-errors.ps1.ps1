# fix-core-errors.ps1
Write-Host "🐘 Fixing SignaMama.Core errors..." -ForegroundColor Cyan

cd C:\Projects\SignaMama\backend

# Add packages to Core
Write-Host "Adding packages to Core..." -ForegroundColor Yellow
dotnet add SignaMama.Core package Microsoft.EntityFrameworkCore -v 8.0.0
dotnet add SignaMama.Core package Microsoft.AspNetCore.Identity.EntityFrameworkCore -v 8.0.0
dotnet add SignaMama.Core package Microsoft.Extensions.Identity.Stores -v 8.0.0

# Fix references
Write-Host "Fixing project references..." -ForegroundColor Yellow
dotnet remove SignaMama.Core reference SignaMama.Infrastructure 2>$null
dotnet add SignaMama.Infrastructure reference SignaMama.Core
dotnet add SignaMama.API reference SignaMama.Core
dotnet add SignaMama.API reference SignaMama.Infrastructure

# Clean and rebuild
Write-Host "Cleaning..." -ForegroundColor Yellow
dotnet clean
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory | Remove-Item -Recurse -Force

Write-Host "Restoring..." -ForegroundColor Yellow
dotnet restore

Write-Host "Building..." -ForegroundColor Yellow
dotnet build

Write-Host "✅ Done!" -ForegroundColor Green