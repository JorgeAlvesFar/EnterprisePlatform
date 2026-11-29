namespace EnterprisePlatform.Api.Validators;

public interface IAuditEventValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class AuditEventValidator : IAuditEventValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
