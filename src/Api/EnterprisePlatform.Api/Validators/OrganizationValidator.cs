namespace EnterprisePlatform.Api.Validators;

public interface IOrganizationValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class OrganizationValidator : IOrganizationValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
