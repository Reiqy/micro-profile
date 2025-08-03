namespace MicroProfile.Models.Configuration;

using System.ComponentModel.DataAnnotations;

public class JwtOptions
{
    [Required]
    public string Key { get; set; } = default!;

    [Required]
    public string Issuer { get; set; } = default!;

    [Required]
    public string Audience { get; set; } = default!;

    public TimeSpan AccessTokenExpiration { get; set; } = TimeSpan.FromHours(1);

    public TimeSpan RefreshTokenExpiration { get; set; } = TimeSpan.FromDays(7);
}
