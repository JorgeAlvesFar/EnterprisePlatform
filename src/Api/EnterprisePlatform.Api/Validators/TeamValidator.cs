namespace EnterprisePlatform.Api.Validators;

public interface ITeamValidator
{
    IReadOnlyList<string> ValidateGetById(long id);
}

public class TeamValidator : ITeamValidator
{
    public IReadOnlyList<string> ValidateGetById(long id)
    {
        var errors = new List<string>();
        if (id <= 0)
            errors.Add("Id inválido.");
        return errors;
    }
}
