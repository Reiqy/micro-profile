namespace MicroProfile.Models.Auth;

public record UserLoginCommand(
    string Username,
    string Password);
