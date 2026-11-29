namespace EnterprisePlatform.Domain.Entities.Cryptography;

/// <summary>Metadados de chave (material sensível não vive no domínio em claro).</summary>
public sealed class KeyMaterial
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? UserId { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}
