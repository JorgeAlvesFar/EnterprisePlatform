namespace EnterprisePlatform.Domain.Entities.Identity;

/// <summary>Dispositivo vinculado a um usuário (sessões / confiança).</summary>
public sealed class Device
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset RegisteredAt { get; set; }
    public bool IsTrusted { get; set; }
}
