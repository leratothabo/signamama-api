# scripts/add-packages.ps1
Write-Host "📦 Adding NuGet packages..." -ForegroundColor Green

cd C:\Projects\SignaMama\backend

# API packages
dotnet add SignaMama.API package Microsoft.EntityFrameworkCore.Design -v 8.0.0
dotnet add SignaMama.API package Microsoft.AspNetCore.Authentication.JwtBearer -v 8.0.0
dotnet add SignaMama.API package Microsoft.AspNetCore.Identity.EntityFrameworkCore -v 8.0.0
dotnet add SignaMama.API package Swashbuckle.AspNetCore -v 6.5.0
dotnet add SignaMama.API package Serilog.AspNetCore -v 8.0.0
dotnet add SignaMama.API package Serilog.Sinks.PostgreSQL -v 2.3.0
dotnet add SignaMama.API package AspNetCore.HealthChecks.NpgSql -v 7.0.0
dotnet add SignaMama.API package Microsoft.AspNetCore.SignalR -v 8.0.0
dotnet add SignaMama.API package Hangfire -v 1.8.6
dotnet add SignaMama.API package Hangfire.PostgreSql -v 1.20.4

# Infrastructure packages
dotnet add SignaMama.Infrastructure package Microsoft.EntityFrameworkCore -v 8.0.0
dotnet add SignaMama.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL -v 8.0.0
dotnet add SignaMama.Infrastructure package AWSSDK.S3 -v 3.7.300
dotnet add SignaMama.Infrastructure package MailKit -v 4.3.0
dotnet add SignaMama.Infrastructure package MimeKit -v 4.3.0
dotnet add SignaMama.Infrastructure package PDFsharp -v 6.0.0
dotnet add SignaMama.Infrastructure package StackExchange.Redis -v 2.7.0

Write-Host "✅ Packages installed!" -ForegroundColor Green