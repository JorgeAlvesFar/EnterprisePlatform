namespace EnterprisePlatform.Api.Validators;

public interface IDepartmentValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class DepartmentValidator : IDepartmentValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
