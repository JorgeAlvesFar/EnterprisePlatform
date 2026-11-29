namespace EnterprisePlatform.Api.Validators;

public interface IRoleValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class RoleValidator : IRoleValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
