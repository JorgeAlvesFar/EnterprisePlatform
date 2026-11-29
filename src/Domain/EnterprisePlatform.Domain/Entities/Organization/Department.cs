namespace EnterprisePlatform.Domain.Entities.Organization;

/// <summary>Unidade do organograma (não implica grupo de comunicação automático).</summary>
public sealed class Department
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
