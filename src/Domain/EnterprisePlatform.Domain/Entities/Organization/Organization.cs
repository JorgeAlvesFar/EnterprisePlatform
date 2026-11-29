namespace EnterprisePlatform.Domain.Entities.Organization;

/// <summary>Entidade raiz de uma organização na plataforma corporativa.</summary>
public sealed class Organization
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
