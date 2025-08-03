namespace MicroProfile.Models.Auth;

public abstract record LoginResult;

public record SuccessfulLoginResult(string AccessToken) : LoginResult;

public record FailedLoginResult : LoginResult;
