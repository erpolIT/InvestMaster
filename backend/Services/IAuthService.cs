using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;

namespace backend.Services;

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(RegisterDto registerDto);
    Task<LoginResult> LoginAsync(LoginDto loginDto, string ipAddress);
    Task<RefreshResult> RefreshTokenAsync(string oldRefreshTokenString, string ipAddress);
    Task<bool> LogoutAsync(string refreshTokenString);
}

public record RegisterResult(bool Succeeded, IEnumerable<IdentityError>? Errors = null);

public record LoginResult(bool Succeeded, string? AccessToken = null, RefreshToken? RefreshToken = null, string? ErrorMessage = null);
public record RefreshResult(bool Succeeded, string? AccessToken = null, RefreshToken? RefreshToken = null, string? ErrorMessage = null);