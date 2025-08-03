namespace MicroProfile.Models.Profile;

public record ProfileDeleteCommand(
    int UserId,
    string Slug);
