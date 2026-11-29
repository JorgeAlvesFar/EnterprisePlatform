namespace EnterprisePlatform.Api.Validators;

public interface IMessageValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class MessageValidator : IMessageValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
