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
    PasswordHasher<User> _passwordHasher,
    IOptions<JwtOptions> _jwtOptions)
    : IAuthService
{
    public async Task<RegisterResult> RegisterAsync(UserLoginDto userLoginDto, CancellationToken ct)
    {
        if (await _dbContext.Set<User>().AnyAsync(ct))
        {
            return new RegisterResult(IsSuccess: false);
        }

        var user = new User()
        {
            Username = userLoginDto.Username,
        };

        user.HashedPassword = _passwordHasher.HashPassword(user, userLoginDto.Password);

        await _dbContext.AddAsync(user, ct);
        await _dbContext.SaveChangesAsync(ct);
        return new RegisterResult(IsSuccess: true);

    }

    public async Task<LoginResult> LoginAsync(HttpContext httpContext, UserLoginDto userLoginDto, CancellationToken ct)
    {
        var user = await _dbContext.Set<User>().FirstOrDefaultAsync(u => u.Username == userLoginDto.Username, ct);
        if (user is null)
        {
            return new FailedLoginResult();
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.HashedPassword, userLoginDto.Password);
        if (result != PasswordVerificationResult.Success)
        {
            return new FailedLoginResult();
        }

        var accessToken = this.GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiration = _timeProvider.GetUtcNow().Add(_jwtOptions.Value.RefreshTokenExpiration);

        await _dbContext.SaveChangesAsync(ct);

        httpContext.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = user.RefreshTokenExpiration,
        });

        return new SuccessfulLoginResult(accessToken);
    }

    public async Task LogoutAsync(HttpContext httpContext, UserLogoutDto logoutDto, CancellationToken ct)
    {
        if (httpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            httpContext.Response.Cookies.Delete("refreshToken");
        }

        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == logoutDto.Username, ct);
        if (user is null)
        {
            return;
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiration = null;

        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<LoginResult> RefreshTokenAsync(HttpContext httpContext, UserRefreshDto userRefreshDto, CancellationToken ct)
    {
        if (!httpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
        {
            return new FailedLoginResult();
        }

        var currentTime = _timeProvider.GetUtcNow();
        var user = await _dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == userRefreshDto.Username
                && u.RefreshToken == refreshToken
                && u.RefreshTokenExpiration > currentTime, ct);
        if (user is null)
        {
            return new FailedLoginResult();
        }

        var accessToken = this.GenerateAccessToken(user);

        httpContext.Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = user.RefreshTokenExpiration,
        });

        return new SuccessfulLoginResult(accessToken);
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
