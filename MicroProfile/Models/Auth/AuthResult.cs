namespace MicroProfile.Models.Auth;

public abstract record AuthResult;

public record SuccessfulAuthResult(string AccessToken) : AuthResult;

public record FailedAuthResult : AuthResult;
