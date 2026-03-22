# fix-core.ps1
Write-Host "🐘 Fixing SignaMama.Core compilation order..." -ForegroundColor Cyan

cd C:\Projects\SignaMama\backend

# Clean everything
Write-Host "Cleaning..." -ForegroundColor Yellow
dotnet clean
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory | Remove-Item -Recurse -Force

# Add using statements to all entity files
$entityFiles = Get-ChildItem -Path .\SignaMama.Core\Entities\*.cs -Recurse

foreach ($file in $entityFiles) {
    $content = Get-Content $file.FullName -Raw
    
    # Check if file already has using SignaMama.Core.Entities
    if ($content -notmatch "using SignaMama.Core.Entities;") {
        # Add using statement after existing usings
        $newContent = $content -replace "using (.*?);\r\n", "$&using SignaMama.Core.Entities;\r\n"
        if ($newContent -eq $content) {
            # No usings found, add at top
            $newContent = "using SignaMama.Core.Entities;\r\n" + $content
        }
        Set-Content $file.FullName $newContent
        Write-Host "✅ Updated: $($file.Name)" -ForegroundColor Green
    }
}

# Build Core first
Write-Host "`nBuilding Core..." -ForegroundColor Yellow
cd SignaMama.Core
dotnet build

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Core built successfully!" -ForegroundColor Green
    
    # Build Infrastructure
    Write-Host "`nBuilding Infrastructure..." -ForegroundColor Yellow
    cd ..\SignaMama.Infrastructure
    dotnet build
    
    # Build API
    Write-Host "`nBuilding API..." -ForegroundColor Yellow
    cd ..\SignaMama.API
    dotnet build
    
    # Final solution build
    Write-Host "`nBuilding Solution..." -ForegroundColor Yellow
    cd ..
    dotnet build
    
    Write-Host "`n🎉 All projects built successfully!" -ForegroundColor Green
} else {
    Write-Host "❌ Core build failed. Check errors above." -ForegroundColor Red
}