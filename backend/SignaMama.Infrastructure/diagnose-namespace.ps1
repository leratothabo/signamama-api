# diagnose-namespace.ps1
Write-Host "🔍 Diagnosing namespace issues..." -ForegroundColor Cyan

cd C:\Projects\SignaMama\backend\SignaMama.Infrastructure

Write-Host "`n1. Current directory structure:" -ForegroundColor Yellow
Get-ChildItem -Directory

Write-Host "`n2. Looking for DbContext files:" -ForegroundColor Yellow
$dbContextFiles = Get-ChildItem -Path . -Filter "*.cs" -Recurse | Select-String "DbContext" -List
if ($dbContextFiles) {
    $dbContextFiles | ForEach-Object {
        Write-Host "   Found: $($_.Path)" -ForegroundColor Green
        $namespace = Select-String -Path $_.Path -Pattern "namespace (\S+)" | ForEach-Object { $_.Matches.Groups[1].Value }
        Write-Host "   Namespace: $namespace" -ForegroundColor Yellow
    }
} else {
    Write-Host "   No DbContext files found!" -ForegroundColor Red
}

Write-Host "`n3. Content of ITokenService.cs (first 20 lines):" -ForegroundColor Yellow
if (Test-Path "Services/ITokenService.cs") {
    Get-Content "Services/ITokenService.cs" -Head 20
} else {
    Write-Host "   ITokenService.cs not found!" -ForegroundColor Red
}

Write-Host "`n4. Checking project references:" -ForegroundColor Yellow
dotnet list reference