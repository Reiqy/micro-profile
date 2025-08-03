namespace MicroProfile.Models.Profile;

using MicroProfile.Data.Entities.Enums;

public record ProfileCreateCommand(
    int UserId,
    string Name,
    Visibility Visibility);
