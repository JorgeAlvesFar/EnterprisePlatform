namespace EnterprisePlatform.Api.Validators;

public interface IUserValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class UserValidator : IUserValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
