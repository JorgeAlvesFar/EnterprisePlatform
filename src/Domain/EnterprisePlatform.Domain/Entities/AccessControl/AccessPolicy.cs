namespace EnterprisePlatform.Domain.Entities.AccessControl;

/// <summary>Política de acesso / classificação aplicada a um ambiente.</summary>
public sealed class AccessPolicy
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Classification { get; set; } = "Internal";
}
