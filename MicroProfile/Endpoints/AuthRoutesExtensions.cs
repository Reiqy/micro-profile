namespace MicroProfile.Endpoints;

using MicroProfile.Models.Auth;
using MicroProfile.Services.Auth;
using MicroProfile.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

public static class AuthRoutesExtensions
{
    public static RouteGroupBuilder MapAuthRoutes(this RouteGroupBuilder group)
    {
        group.MapPost("/auth/register", Register);
        group.MapPost("/auth/login", Login);
        group.MapPost("/auth/refresh", Refresh);
        group.MapPost("/auth/logout", Logout);
        group.MapGet("/auth/me", Me);

        return group;
    }

    public static async Task<IResult> Register(
        [FromServices] IAuthService authService,
        [FromBody] UserLoginDto loginDto,
        CancellationToken ct)
    {
        var result = await authService.RegisterAsync(loginDto, ct);
        return result.IsSuccess ? Results.Created() : Results.BadRequest();
    }

    public static async Task<IResult> Login(
        [FromServices] IAuthService authService,
        [FromBody] UserLoginDto loginDto,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var result = await authService.LoginAsync(httpContext, loginDto, ct);
        return result switch
        {
            SuccessfulLoginResult successfulLoginResult => Results.Ok(successfulLoginResult),
            _ => Results.Unauthorized(),
        };
    }

    public static async Task<IResult> Refresh(
        [FromServices] IAuthService authService,
        [FromBody] UserRefreshDto refreshDto,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var result = await authService.RefreshTokenAsync(httpContext, refreshDto, ct);
        return result switch
        {
            SuccessfulLoginResult successfulLoginResult => Results.Ok(successfulLoginResult),
            _ => Results.Unauthorized(),
        };
    }

    [Authorize]
    public static async Task<IResult> Logout(
        [FromServices] IAuthService authService,
        [FromBody] UserLogoutDto logoutDto,
        HttpContext httpContext,
        CancellationToken ct)
    {
        await authService.LogoutAsync(httpContext, logoutDto, ct);
        return Results.Ok();
    }

    [Authorize]
    public static async Task<IResult> Me(
        [FromServices] IUserService userService,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        var username = user.Identity?.Name ?? throw new InvalidOperationException();
        var userInfo = await userService.GetUserInfoAsync(username, ct);
        return userInfo is null ? Results.NotFound() : Results.Ok(userInfo);
    }
}
 