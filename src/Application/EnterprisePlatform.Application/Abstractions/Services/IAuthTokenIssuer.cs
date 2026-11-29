using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IAuthTokenIssuer
{
    (string Token, DateTime ExpiresAtUtc) Issue(User user);
}
