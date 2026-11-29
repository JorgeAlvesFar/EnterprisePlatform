namespace EnterprisePlatform.Domain.Entities.Organization;

/// <summary>Equipe organizacional — distinta de grupos livres de conversa.</summary>
public sealed class Team
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? DepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
