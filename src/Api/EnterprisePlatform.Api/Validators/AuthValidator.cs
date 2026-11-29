using EnterprisePlatform.Api.Contracts.Requests;

namespace EnterprisePlatform.Api.Validators;

public interface IAuthValidator
{
    IReadOnlyList<string> ValidateLogin(LoginRequest request);
}

public class AuthValidator : IAuthValidator
{
    public IReadOnlyList<string> ValidateLogin(LoginRequest request)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("E-mail é obrigatório.");
        if (string.IsNullOrWhiteSpace(request.Password))
            errors.Add("Senha é obrigatória.");
        return errors;
    }
}
