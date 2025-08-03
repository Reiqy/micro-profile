namespace MicroProfile.Models.Profile;

using MicroProfile.Data.Entities.Enums;

public record ProfileDetails(
    int UserId,
    string Name,
    string Slug,
    Visibility Visibility,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
