namespace EnterprisePlatform.Domain.Entities;

/// <summary>
/// Entidade raiz de uma organização na plataforma corporativa.
/// Placeholder — modelo de domínio será expandido na fase de fundação.
/// </summary>
public sealed class Organization
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}
