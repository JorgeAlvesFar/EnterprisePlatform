using EnterprisePlatform.Application.Models.Auth;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IAuthService
{
    LoginResult? Login(string email, string password);
    AuthUserDto? GetCurrentUser(long userId);
}
