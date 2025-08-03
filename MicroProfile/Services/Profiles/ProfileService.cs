namespace MicroProfile.Services.Profiles;

using MicroProfile.Data;
using MicroProfile.Data.Entities;
using MicroProfile.Data.Entities.Enums;
using MicroProfile.Models.Crud;
using MicroProfile.Models.Profile;
using Microsoft.EntityFrameworkCore;
using NanoidDotNet;
using System.Text.RegularExpressions;

public class ProfileService(
    AppDbContext _dbContext,
    TimeProvider _timeProvider) : IProfileService
{
    public async Task<CrudOperationResult> CreateProfileAsync(ProfileCreateCommand command, CancellationToken ct)
    {
        var profile = new Profile()
        {
            UserId = command.UserId,
            Name = command.Name,
            Slug = await GenerateSlug(command.Name),
            Visibility = command.Visibility,
            CreatedAt = _timeProvider.GetUtcNow(),
            UpdatedAt = _timeProvider.GetUtcNow(),
        };

        _dbContext.Add(profile);
        await _dbContext.SaveChangesAsync(ct);
        return new CreatedCrudResult(profile.Slug);
    }

    public async Task<CrudOperationResult> DeleteProfileAsync(ProfileDeleteCommand command, CancellationToken ct)
    {
        var profile = _dbContext.Set<Profile>()
            .FirstOrDefaultAsync(p => p.UserId == command.UserId
                && p.Slug == command.Slug, ct);
        if (profile is null)
        {
            return new NotFoundCrudResult();
        }

        _dbContext.Remove(profile);
        await _dbContext.SaveChangesAsync(ct);
        return new DeletedCrudResult();
    }

    public async Task<List<ProfileDetails>> GetProfilesAsync(int? userId, CancellationToken ct)
    {
        if (userId is null)
        {
            return [];
        }

        var profiles = await _dbContext.Set<Profile>()
            .Where(p => p.UserId == userId)
            .Select(p => new ProfileDetails(
                p.UserId,
                p.Name,
                p.Slug,
                p.Visibility,
                p.CreatedAt,
                p.UpdatedAt))
            .OrderByDescending(p => p.UpdatedAt)
            .ToListAsync(ct);
        return profiles;
    }

    public async Task<ProfileDetails?> GetProfileAsync(string slug, int? userId, CancellationToken ct)
    {
        var profile = await _dbContext.Set<Profile>()
            .Select(p => new ProfileDetails(
                p.UserId,
                p.Name,
                p.Slug,
                p.Visibility,
                p.CreatedAt,
                p.UpdatedAt))
            .FirstOrDefaultAsync(p => p.Slug == slug, ct);
        if (profile is null)
        {
            return null;
        }

        if (profile.Visibility == Visibility.Private || profile.UserId != userId)
        {
            return null;
        }

        return profile;
    }

    private static async Task<string> GenerateSlug(string name)
    {
        var slug = Slugify(name);
        var nanoid = await Nanoid.GenerateAsync(size: 6);
        return $"{slug}-{nanoid}";
    }

    private static string Slugify(string input)
    {
        var slug = input
            .ToLowerInvariant()
            .Trim()
            .Replace(" ", "-");

        slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");

        return slug;
    }
}
