using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using backend.Database;
using backend.Infrastructure;
using backend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authService.RegisterAsync(registerDto);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "User registered successfully" });
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _authService.LoginAsync(loginDto, ipAddress);

        if (!result.Succeeded)
        {
            return Unauthorized(new { message = result.ErrorMessage });
        }

        SetRefreshTokenCookie(result.RefreshToken!.Token, result.RefreshToken.Expires);
        
        return Ok(new { token = result.AccessToken, message = "Logged in" });
    }
    
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshTokenString = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshTokenString))
        {
            return Unauthorized(new { message = "No refresh tokena." });
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _authService.RefreshTokenAsync(refreshTokenString, ipAddress);

        if (!result.Succeeded)
        {
            return Unauthorized(new { message = result.ErrorMessage });
        }

        SetRefreshTokenCookie(result.RefreshToken!.Token, result.RefreshToken.Expires);
        return Ok(new { accessToken = result.AccessToken }); 
    }

    
    private void SetRefreshTokenCookie(string token, DateTime expires)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = expires,
            Secure = true,
            SameSite = SameSiteMode.Strict,
        };
        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}

public class LoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class RegisterDto
{
    [Required]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; }
    [Required]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
    [Required]
    [JsonPropertyName("password_repeat")]
    public string ConfirmPassword { get; set; }
}