namespace MicroProfile.Services.Auth;

using MicroProfile.Models.Auth;

public interface IAuthService
{
    public Task<RegisterResult> RegisterAsync(UserRegisterCommand command, CancellationToken ct);

    public Task<AuthResult> LoginAsync(UserLoginCommand command, CancellationToken ct);

    public Task<AuthResult> RefreshTokenAsync(UserRefreshCommand command, CancellationToken ct);
    
    public Task LogoutAsync(UserLogoutCommand command, CancellationToken ct);

    public int? GetCurrentUserId();
}
