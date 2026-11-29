using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class Team : Entity
{
    [Column("OrganizationId")]
    public Organization? Organization { get; set; }
    [Column("DepartmentId")]
    public Department? Department { get; set; }
    public string Name { get; set; } = string.Empty;
}
