using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SignaMama.Core.DTOs;
using SignaMama.Core.Entities;
using SignaMama.Infrastructure.Data;
using SignaMama.Infrastructure.Services;
using System.Security.Claims;

namespace SignaMama.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _context;  // Added this
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ITokenService tokenService,
        ApplicationDbContext context,  // Added this
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _context = context;  // Added this
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        try
        {
            // Check if user exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                return BadRequest(new { message = "User already exists" });
            }

            // Create new user
            var user = new User
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Company = dto.Company,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            // Add to default role
            await _userManager.AddToRoleAsync(user, "User");

            // Create default settings
            var settings = new UserSettings
            {
                UserId = user.Id,
                DateFormat = "MM/dd/yyyy",
                Language = "en",
                EmailNotifications = true
            };
            
            _context.UserSettings.Add(settings);
            await _context.SaveChangesAsync();

            // Generate tokens
            var token = _tokenService.CreateToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            await _tokenService.SaveRefreshToken(
                user.Id, 
                refreshToken, 
                Request.Headers["User-Agent"],
                HttpContext.Connection.RemoteIpAddress?.ToString());

            var response = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(60),
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Company = user.Company,
                    CreatedAt = user.CreatedAt,
                    EmailConfirmed = user.EmailConfirmed
                }
            };

            _logger.LogInformation("User {Email} registered successfully", user.Email);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, new { message = "An error occurred during registration" });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, true);
            
            if (result.IsLockedOut)
            {
                return Unauthorized(new { message = "Account locked. Please try again later." });
            }

            if (!result.Succeeded)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            // Revoke old refresh tokens
            await _tokenService.RevokeRefreshToken(user.Id);

            // Generate new tokens
            var token = _tokenService.CreateToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            await _tokenService.SaveRefreshToken(
                user.Id, 
                refreshToken,
                Request.Headers["User-Agent"],
                HttpContext.Connection.RemoteIpAddress?.ToString());

            var response = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(60),
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Company = user.Company,
                    Logo = user.Logo,
                    CreatedAt = user.CreatedAt,
                    EmailConfirmed = user.EmailConfirmed
                }
            };

            _logger.LogInformation("User {Email} logged in successfully", user.Email);
            
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(500, new { message = "An error occurred during login" });
        }
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh([FromBody] RefreshTokenDto dto)
    {
        try
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(dto.Token);
            if (principal == null)
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid token claims" });
            }

            var user = await _userManager.FindByIdAsync(userId);
            
            if (user == null)
            {
                return Unauthorized(new { message = "User not found" });
            }

            var isValid = await _tokenService.ValidateRefreshToken(user.Id, dto.RefreshToken);
            if (!isValid)
            {
                return Unauthorized(new { message = "Invalid refresh token" });
            }

            // Revoke old refresh token
            await _tokenService.RevokeRefreshToken(user.Id);

            // Generate new tokens
            var newToken = _tokenService.CreateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            await _tokenService.SaveRefreshToken(
                user.Id, 
                newRefreshToken,
                Request.Headers["User-Agent"],
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(new AuthResponseDto
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(60),
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Company = user.Company,
                    Logo = user.Logo,
                    CreatedAt = user.CreatedAt,
                    EmailConfirmed = user.EmailConfirmed
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                await _tokenService.RevokeRefreshToken(userId);
            }

            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid user" });
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(new UserDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Company = user.Company,
                Logo = user.Logo,
                CreatedAt = user.CreatedAt,
                EmailConfirmed = user.EmailConfirmed
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }
}

public class RefreshTokenDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
