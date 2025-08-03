namespace MicroProfile.Endpoints;

using MicroProfile.Data.Entities.Enums;
using MicroProfile.Models.Crud;
using MicroProfile.Models.Profile;
using MicroProfile.Services.Auth;
using MicroProfile.Services.Profiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TypeGen.Core.TypeAnnotations;

public static class ProfilesRoutesExtensions
{
    public static RouteGroupBuilder MapProfilesRoutes(this RouteGroupBuilder group)
    {
        group.MapPost("/profiles", Create);
        group.MapGet("/profiles", Get);
        group.MapGet("/profiles/{slug}", GetOne)
            .WithName("GerProfileBySlug");
        group.MapDelete("/profiles/{slug}", Delete);

        return group;
    }

    [Authorize]
    private static async Task<IResult> Create(
        [FromServices] IAuthService authService,
        [FromServices] IProfileService profileService,
        [FromBody] ProfileCreateRequestDto profileCreateRequestDto,
        CancellationToken ct)
    {
        var userId = authService.GetCurrentUserId();
        if (userId is null || userId.Value != profileCreateRequestDto.UserId)
        {
            return Results.Unauthorized();
        }

        var result = await profileService.CreateProfileAsync(
            new ProfileCreateCommand(
                profileCreateRequestDto.UserId,
                profileCreateRequestDto.Name,
                profileCreateRequestDto.Visibility), ct);
        return result switch
        {
            CreatedCrudResult createdResult => Results.CreatedAtRoute(
                routeName: "GetProfileBySlug",
                routeValues: new { slug = createdResult.Slug },
                new ProfileCreateResponseDto(createdResult.Slug)),
            _ => Results.BadRequest(),
        };
    }

    [Authorize]
    private static async Task<IResult> Get(
        [FromServices] IAuthService authService,
        [FromServices] IProfileService profileService,
        CancellationToken ct)
    {
        var userId = authService.GetCurrentUserId();
        var profiles = await profileService.GetProfilesAsync(userId, ct);
        return Results.Ok(new ProfileGetResponseDto(profiles));
    }

    public static async Task<IResult> GetOne(
        [FromServices] IAuthService authService,
        [FromServices] IProfileService profileService,
        string slug,
        CancellationToken ct)
    {
        var userId = authService.GetCurrentUserId();
        var profile = await profileService.GetProfileAsync(slug, userId, ct);
        if (profile is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(new ProfileGetOneResponseDto(profile));
    }

    [Authorize]
    public static async Task<IResult> Delete(
        [FromServices] IAuthService authService,
        [FromServices] IProfileService profileService,
        string slug,
        CancellationToken ct)
    {
        var userId = authService.GetCurrentUserId();
        if (userId is null)
        {
            return Results.Unauthorized();
        }

        var result = await profileService.DeleteProfileAsync(new ProfileDeleteCommand(userId.Value, slug), ct);
        return result switch
        {
            DeletedCrudResult => Results.NoContent(),
            _ => Results.NotFound(),
        };
    }

    [ExportTsInterface]
    private record ProfileCreateRequestDto(int UserId, string Name, Visibility Visibility);

    [ExportTsInterface]
    private record ProfileCreateResponseDto(string Slug);

    [ExportTsInterface]
    private record ProfileGetOneResponseDto(ProfileDetails Profile);

    [ExportTsInterface]
    private record ProfileGetResponseDto(List<ProfileDetails> ProfileDetails);
}
