namespace EnterprisePlatform.Domain.Entities.Base;

/// <summary>Entidade base com auditoria e soft-delete (padrão Hub).</summary>
public abstract class Entity
{
    public long? Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public long? CreatedUserId { get; set; }
    public DateTime UpdatedAt { get; set; }
    public long? UpdatedUserId { get; set; }
    public DateTime? DeletedAt { get; set; }
}
