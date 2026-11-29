using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Application.Models.Auth;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IAuthTokenIssuer _tokenIssuer;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IAuthTokenIssuer tokenIssuer,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenIssuer = tokenIssuer;
        _logger = logger;
    }

    public LoginResult? Login(string email, string password)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var user = _userRepository.GetByEmail(normalized);
        if (user is null || user.DeletedAt is not null || !string.Equals(user.Status, "active", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("[Auth.Login] usuário não encontrado ou inativo: {Email}", normalized);
            return null;
        }

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verify == PasswordVerificationResult.Failed)
        {
            _logger.LogInformation("[Auth.Login] senha inválida: {Email}", normalized);
            return null;
        }

        var (token, expiresAt) = _tokenIssuer.Issue(user);
        return new LoginResult
        {
            Token = token,
            ExpiresAtUtc = expiresAt,
            User = ToDto(user),
        };
    }

    public AuthUserDto? GetCurrentUser(long userId)
    {
        var user = _userRepository.GetById(userId);
        if (user is null || user.DeletedAt is not null)
            return null;
        return ToDto(user);
    }

    private static AuthUserDto ToDto(User user) => new()
    {
        Id = user.Id ?? 0,
        DisplayName = user.DisplayName,
        Email = user.Email,
        JobTitle = user.JobTitle,
    };
}
