using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class Role : Entity
{
    [Column("OrganizationId")]
    public Organization? Organization { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
