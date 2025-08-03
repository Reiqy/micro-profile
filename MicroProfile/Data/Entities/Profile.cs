namespace MicroProfile.Data.Entities;

using MicroProfile.Data.Entities.Enums;

public class Profile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = default!;

    public string Slug { get; set; } = default!;

    public Visibility Visibility { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
