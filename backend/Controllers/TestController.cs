using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SignaMama.Core.Entities;
using SignaMama.Infrastructure.Data;

namespace SignaMama.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            message = "🐘 SignaMama API is running!",
            tagline = "The Mama of All Signatures",
            timestamp = DateTime.UtcNow
        });
    }

    [HttpGet("weatherforecast")]
    public IActionResult WeatherForecast()
    {
        var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
        var forecast = Enumerable.Range(1, 5).Select(index =>
            new
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = summaries[Random.Shared.Next(summaries.Length)]
            })
            .ToArray();
        
        return Ok(forecast);
    }
}
