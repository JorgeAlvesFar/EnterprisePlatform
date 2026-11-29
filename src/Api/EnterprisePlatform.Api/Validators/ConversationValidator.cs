namespace EnterprisePlatform.Api.Validators;

public interface IConversationValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class ConversationValidator : IConversationValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
