namespace MicroProfile.Services.Auth;

using MicroProfile.Data;
using MicroProfile.Data.Entities;
using MicroProfile.Models.Auth;
using MicroProfile.Models.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

public class AuthService(
    AppDbContext _dbContext,
    TimeProvider _timeProvider,
    IHttpContextAccessor _httpContextAccessor,
    PasswordHasher<User> _passwordHasher,
    IOptions<JwtOptions> _jwtOptions)
    : IAuthService
{
    public async Task<RegisterResult> RegisterAsync(UserRegisterCommand command, CancellationToken ct)
    {
        if (await _dbContext.Set<User>().AnyAsync(ct))
        {
            return new RegisterResult(IsSuccess: false);
        }

        var user = new User()
        {
            Username = command.Username,
        };

        user.HashedPassword = _passwordHasher.HashPassword(user, command.Password);

        await _dbContext.AddAsync(user, ct);
        await _dbContext.SaveChangesAsync(ct);
        return new RegisterResult(IsSuccess: true);

    }

    public async Task<AuthResult> LoginAsync(UserLoginCommand command, CancellationToken ct)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return new FailedAuthResult();
        }

        var user = await _dbContext.Set<User>().FirstOrDefaultAsync(u => u.Username == command.Username, ct);
        if (user is null)
        {
            return new FailedAuthResult();
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.HashedPassword, command.Password);
        if (result != PasswordVerificationResult.Success)
        {
            return new FailedAuthResult();
        }

        var accessToken = this.GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresAt = _timeProvider.GetUtcNow().Add(_jwtOptions.Value.RefreshTokenExpiration);

        await _dbContext.SaveChangesAsync(ct);

        httpContext.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = user.RefreshTokenExpiresAt,
        });

        return new SuccessfulAuthResult(accessToken);
    }

    public async Task LogoutAsync(UserLogoutCommand command, CancellationToken ct)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return;
        }

        if (httpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            httpContext.Response.Cookies.Delete("refreshToken");
        }

        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == command.Username, ct);
        if (user is null)
        {
            return;
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiresAt = null;

        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<AuthResult> RefreshTokenAsync(UserRefreshCommand command, CancellationToken ct)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return new FailedAuthResult();
        }

        if (!httpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            return new FailedAuthResult();
        }

        var currentTime = _timeProvider.GetUtcNow();
        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == command.Username
                && u.RefreshToken == refreshToken
                && u.RefreshTokenExpiresAt > currentTime, ct);
        if (user is null)
        {
            return new FailedAuthResult();
        }

        var accessToken = this.GenerateAccessToken(user);

        httpContext.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = user.RefreshTokenExpiresAt,
        });

        return new SuccessfulAuthResult(accessToken);
    }

    public int? GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return null;
        }

        var user = httpContext.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null)
        {
            return null;
        }

        return int.TryParse(userIdClaim.Value, out var id) ? id : null;
    }

    private string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Value.Issuer,
            audience: _jwtOptions.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.Add(_jwtOptions.Value.AccessTokenExpiration),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Value.Key)),
                SecurityAlgorithms.HmacSha256));

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return tokenString;
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
