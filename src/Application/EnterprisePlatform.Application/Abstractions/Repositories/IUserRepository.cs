using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IUserRepository
{
    User? GetById(long id);
    User? GetByEmail(string email);
    void EnsureFoundationSchema();
    void EnsureSeedUser(string email, string displayName, string jobTitle, string passwordHash);
}
