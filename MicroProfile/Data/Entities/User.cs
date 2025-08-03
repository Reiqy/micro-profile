namespace MicroProfile.Data.Entities;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = default!;

    public string HashedPassword { get; set; } = default!;

    public string? RefreshToken { get; set; }

    public DateTimeOffset? RefreshTokenExpiration { get; set; }
}
