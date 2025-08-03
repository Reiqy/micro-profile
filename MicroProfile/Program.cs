using MicroProfile.Data;
using MicroProfile.Data.Entities;
using MicroProfile.Endpoints;
using MicroProfile.Models.Configuration;
using MicroProfile.Services.Auth;
using MicroProfile.Services.Profiles;
using MicroProfile.Services.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var jwtOptionsSection = builder.Configuration
            .GetSection("Jwt");
        if (!jwtOptionsSection.Exists())
        {
            throw new InvalidOperationException();
        }

        builder.Services
            .AddOptions<JwtOptions>()
            .Bind(jwtOptionsSection)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddDbContext<AppDbContext>(
            options =>
            {
                var connectionString = builder.Configuration.GetConnectionString("Default")?
                    .Replace("${DB_PASSWORD}", Environment.GetEnvironmentVariable("DB_PASSWORD")) ?? throw new InvalidOperationException();
                options.UseNpgsql(connectionString);
            });

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<PasswordHasher<User>>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IProfileService, ProfileService>();

        var jwtOptions = jwtOptionsSection
            .Get<JwtOptions>() ?? throw new InvalidOperationException();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key))
                };
            });

        builder.Services.AddAuthorization();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("VueDevPolicy", policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        var app = builder.Build();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGroup("/api")
            .MapAuthRoutes();

        app.Run();
    }
}