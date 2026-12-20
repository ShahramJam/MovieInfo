using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Options;
using MovieInfo.Service.Contracts;
using MovieInfo.Services.Logging;
using MovieInfo.Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Services;

public sealed class AuthService(
    IIdentityService identityService,
    IOptions<JwtSettings> jwtOptions,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await identityService.ValidateCredentialsAsync(request.Username, request.Password, ct);
        if (user is null)
        {
            logger.LoginFailed(request.Username);
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        var token = GenerateToken(user);
        logger.TokenIssued(user.UserName);

        return token;
    }

    public async Task<TokenResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var result = await identityService.CreateUserAsync(
            request.Username,
            request.Email,
            request.Password,
            role: "User",
            ct);

        if (!result.Succeeded)
        {
            throw new BadRequestException(string.Join(" ", result.Errors));
        }

        var createdUser = await identityService.ValidateCredentialsAsync(request.Username, request.Password, ct)
            ?? throw new InvalidOperationException("Newly registered user could not be loaded.");

        var token = GenerateToken(createdUser);
        logger.TokenIssued(createdUser.UserName);

        return token;
    }

    private TokenResponse GenerateToken(IdentityUserInfo user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
        }

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        if (user.Claims is not null)
        {
            foreach (var (type, value) in user.Claims)
            {
                claims.Add(new Claim(type, value));
            }
        }

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return new TokenResponse(tokenString, expiresAt);
    }
}
