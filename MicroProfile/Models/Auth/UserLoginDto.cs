namespace MicroProfile.Models.Auth;

public record UserLoginDto(
    string Username,
    string Password);
