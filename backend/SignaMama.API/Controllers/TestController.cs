using Microsoft.AspNetCore.Mvc;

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
}
