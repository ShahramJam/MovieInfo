using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MovieInfo.Core.Options;
using MovieInfo.Shared.Constants;
using System;
using System.Text;

namespace MovieInfo.API.Extensions.DI;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection(JwtSettings.SectionName);

        services.AddOptions<JwtSettings>()
            .Bind(jwtSection)
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Secret)
                            && Encoding.UTF8.GetByteCount(settings.Secret) >= 32,
                "JwtSettings:Secret must be at least 32 bytes (256 bits) long.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Issuer),
                "JwtSettings:Issuer must be configured.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Audience),
                "JwtSettings:Audience must be configured.")
            .ValidateOnStart();

        var jwtSettings = jwtSection.Get<JwtSettings>()
            ?? throw new InvalidOperationException($"Configuration section '{JwtSettings.SectionName}' not found.");

        var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
        });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthPolicies.CanDeleteMovies, policy =>
                policy.RequireRole("Admin")
                      .RequireClaim(CustomClaimTypes.CanDeleteMovies, "true"));

        return services;
    }
}
