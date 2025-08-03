namespace MicroProfile.Services.Auth;

using MicroProfile.Models.Auth;

public interface IAuthService
{
    public Task<RegisterResult> RegisterAsync(UserLoginDto userDto, CancellationToken ct);

    public Task<LoginResult> LoginAsync(HttpContext httpContext, UserLoginDto userDto, CancellationToken ct);

    public Task<LoginResult> RefreshTokenAsync(HttpContext httpContext, UserRefreshDto userRefreshDto, CancellationToken ct);
    
    public Task LogoutAsync(HttpContext httpContext, UserLogoutDto logoutDto, CancellationToken ct);
}
