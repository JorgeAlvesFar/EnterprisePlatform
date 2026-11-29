namespace EnterprisePlatform.Domain.Entities.Identity;

/// <summary>Colaborador / identidade de domínio (sem acoplamento a auth ou ORM).</summary>
public sealed class User
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
