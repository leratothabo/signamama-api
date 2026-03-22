# show-errors.ps1
Write-Host "🔍 Showing SignaMama build errors..." -ForegroundColor Cyan

cd C:\Projects\SignaMama\backend

Write-Host "`n📦 Package vulnerabilities:" -ForegroundColor Yellow
dotnet list package --vulnerable

Write-Host "`n🔧 Building API project with errors:" -ForegroundColor Yellow
dotnet build SignaMama.API -v minimal 2>&1 | Select-String "error"

Write-Host "`n⚠️  Warnings:" -ForegroundColor Yellow
dotnet build SignaMama.API -v minimal 2>&1 | Select-String "warning"