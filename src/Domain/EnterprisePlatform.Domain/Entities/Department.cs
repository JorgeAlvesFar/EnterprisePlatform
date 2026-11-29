using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class Department : Entity
{
    [Column("OrganizationId")]
    public Organization? Organization { get; set; }
    [Column("ParentDepartmentId")]
    public Department? ParentDepartment { get; set; }
    public string Name { get; set; } = string.Empty;
}
