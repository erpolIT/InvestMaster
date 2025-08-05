using backend.Controllers;
using backend.Database;
using backend.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;


public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly ApiDbContext _context;
    private readonly TokenProvider _tokenProvider; 

    public AuthService(UserManager<User> userManager, ApiDbContext context, TokenProvider tokenProvider)
    {
        _userManager = userManager;
        _context = context;
        _tokenProvider = tokenProvider;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterDto registerDto)
    {
        if (registerDto.Password != registerDto.ConfirmPassword)
        {
            return new RegisterResult(false, new[] { new IdentityError { Description = "Hasła nie są zgodne." } });
        }
        
        var user = new User
        {
            Email = registerDto.Email,
            UserName = registerDto.Email,
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        return new RegisterResult(result.Succeeded, result.Errors);
    }
    
    public async Task<LoginResult> LoginAsync(LoginDto loginDto, string ipAddress)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            return new LoginResult(false, ErrorMessage: "Nieprawidłowy email lub hasło.");
        }

        var accessToken = _tokenProvider.Create(user);
        var refreshToken = _tokenProvider.GenerateRefreshToken(ipAddress);
        refreshToken.UserId = user.Id;

        await _context.RefreshTokens.AddAsync(refreshToken);
        await _context.SaveChangesAsync();
        
        return new LoginResult(true, AccessToken: accessToken, RefreshToken: refreshToken);
    }

    public async Task<RefreshResult> RefreshTokenAsync(string oldRefreshTokenString, string ipAddress)
    {
        
        var oldRefreshToken = await _context.RefreshTokens
            .Include(rt => rt.User) 
            .SingleOrDefaultAsync(rt => rt.Token == oldRefreshTokenString);

        if (oldRefreshToken == null)
        {
            return new RefreshResult(false, ErrorMessage: "Nieprawidłowy refresh token.");
        }
    
        if (oldRefreshToken.IsRevoked)
        {
            return new RefreshResult(false, ErrorMessage: "Ten token został już wykorzystany. Ze względów bezpieczeństwa sesja została zakończona.");
        }

        if (oldRefreshToken.IsExpired)
        {
            return new RefreshResult(false, ErrorMessage: "Sesja wygasła. Proszę zalogować się ponownie.");
        }
    
        var newAccessToken = _tokenProvider.Create(oldRefreshToken.User);

        var newRefreshToken = _tokenProvider.GenerateRefreshToken(ipAddress);
        newRefreshToken.UserId = oldRefreshToken.UserId;

        oldRefreshToken.Revoked = DateTime.UtcNow;
        oldRefreshToken.RevokedByIp = ipAddress;
        oldRefreshToken.ReplacedByToken = newRefreshToken.Token;

        await _context.RefreshTokens.AddAsync(newRefreshToken);
        await _context.SaveChangesAsync();

        return new RefreshResult(true, AccessToken: newAccessToken, RefreshToken: newRefreshToken);
    }

    public async Task<bool> LogoutAsync(string refreshTokenString)
    {
        var refreshToken = await _context.RefreshTokens
            .SingleOrDefaultAsync(rt => rt.Token == refreshTokenString);

        if (refreshToken == null || !refreshToken.IsActive)
        {
            return false; // Nic do zrobienia
        }

        refreshToken.Revoked = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}