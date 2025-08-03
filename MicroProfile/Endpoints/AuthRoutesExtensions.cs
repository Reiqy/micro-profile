namespace MicroProfile.Endpoints;

using MicroProfile.Models.Auth;
using MicroProfile.Models.User;
using MicroProfile.Services.Auth;
using MicroProfile.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TypeGen.Core.TypeAnnotations;

public static class AuthRoutesExtensions
{
    public static RouteGroupBuilder MapAuthRoutes(this RouteGroupBuilder group)
    {
        group.MapPost("/auth/register", RegisterAsync);
        group.MapPost("/auth/login", LoginAsync);
        group.MapPost("/auth/refresh", RefreshAsync);
        group.MapPost("/auth/logout", LogoutAsync);
        group.MapGet("/auth/me", MeAsync);

        return group;
    }

    private static async Task<IResult> RegisterAsync(
        [FromServices] IAuthService authService,
        [FromBody] RegisterRequestDto registerRequestDto,
        CancellationToken ct)
    {
        var result = await authService.RegisterAsync(
            new UserRegisterCommand(registerRequestDto.Username, registerRequestDto.Password), ct);
        return result.IsSuccess ? Results.Created() : Results.BadRequest();
    }

    private static async Task<IResult> LoginAsync(
        [FromServices] IAuthService authService,
        [FromBody] LoginRequestDto loginRequestDto,
        CancellationToken ct)
    {
        var result = await authService.LoginAsync(
            new UserLoginCommand(loginRequestDto.Username, loginRequestDto.Password), ct);
        return result switch
        {
            SuccessfulAuthResult successfulLoginResult => Results.Ok(new TokenResponseDto(successfulLoginResult.AccessToken)),
            _ => Results.Unauthorized(),
        };
    }

    private static async Task<IResult> RefreshAsync(
        [FromServices] IAuthService authService,
        [FromBody] RefreshRequestDto refreshRequestDto,
        CancellationToken ct)
    {
        var result = await authService.RefreshTokenAsync(
            new UserRefreshCommand(refreshRequestDto.Username), ct);
        return result switch
        {
            SuccessfulAuthResult successfulLoginResult => Results.Ok(new TokenResponseDto(successfulLoginResult.AccessToken)),
            _ => Results.Unauthorized(),
        };
    }

    [Authorize]
    private static async Task<IResult> LogoutAsync(
        [FromServices] IAuthService authService,
        [FromBody] LogoutRequestDto logoutRequestDto,
        CancellationToken ct)
    {
        await authService.LogoutAsync(
            new UserLogoutCommand(logoutRequestDto.Username), ct);
        return Results.Ok();
    }

    [Authorize]
    private static async Task<IResult> MeAsync(
        [FromServices] IAuthService authService,
        [FromServices] IUserService userService,
        CancellationToken ct)
    {
        var userId = authService.GetCurrentUserId();
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var userInfo = await userService.GetUserInfoAsync(userId.Value, ct);
        return userInfo is null ? Results.NotFound() : Results.Ok(new MeResponseDto(userInfo));
    }

    [ExportTsInterface]
    private record RegisterRequestDto(string Username, string Password);

    [ExportTsInterface]
    private record LoginRequestDto(string Username, string Password);

    [ExportTsInterface]
    private record RefreshRequestDto(string Username);

    [ExportTsInterface]
    private record LogoutRequestDto(string Username);

    [ExportTsInterface]
    private record MeResponseDto(UserDetails UserInfo);

    [ExportTsInterface]
    private record TokenResponseDto(string AccessToken);
}
 