cd C:\Projects\SignaMama\backend\SignaMama.API

@"
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=signamama;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "Secret": "your-super-secret-key-min-32-chars-long-here",
    "Issuer": "SignaMama",
    "Audience": "SignaMama",
    "ExpirationInMinutes": 60
  }
}
"@ | Out-File -FilePath "appsettings.json" -Encoding utf8