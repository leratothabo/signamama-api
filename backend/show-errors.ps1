Write-Host "🔍 Showing SignaMama build errors..." -ForegroundColor Cyan

Write-Host "`n📦 Package vulnerabilities:" -ForegroundColor Yellow
dotnet list package --vulnerable

Write-Host "`n🔧 Building solution with errors:" -ForegroundColor Yellow
dotnet build -v minimal 2>&1 | Select-String "error"

Write-Host "`n⚠️  Warnings:" -ForegroundColor Yellow
dotnet build -v minimal 2>&1 | Select-String "warning"
