using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace EnterprisePlatform.Api.Security;

public sealed class JwtAuthTokenIssuer : IAuthTokenIssuer
{
    private readonly byte[] _key;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly TimeSpan _lifetime;

    public JwtAuthTokenIssuer(IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = configuration["Auth:SigningKey"]
            ?? Environment.GetEnvironmentVariable("ENTERPRISEPLATFORM_AUTH_SIGNING_KEY");

        if (string.IsNullOrWhiteSpace(configured))
        {
            if (!environment.IsDevelopment())
                throw new InvalidOperationException("Defina Auth:SigningKey ou ENTERPRISEPLATFORM_AUTH_SIGNING_KEY.");

            configured = "dev-only-signing-key-change-me-32chars!!";
        }

        _key = Encoding.UTF8.GetBytes(configured);
        _issuer = configuration["Auth:Issuer"] ?? "enterpriseplatform";
        _audience = configuration["Auth:Audience"] ?? "enterpriseplatform";
        _lifetime = TimeSpan.FromHours(8);
    }

    public (string Token, DateTime ExpiresAtUtc) Issue(User user)
    {
        var expires = DateTime.UtcNow.Add(_lifetime);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, (user.Id ?? 0).ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("name", user.DisplayName),
            new("job_title", user.JobTitle),
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(_key),
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }

    public TokenValidationParameters CreateValidationParameters() => new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = _issuer,
        ValidAudience = _audience,
        IssuerSigningKey = new SymmetricSecurityKey(_key),
        ClockSkew = TimeSpan.FromMinutes(1),
    };
}
