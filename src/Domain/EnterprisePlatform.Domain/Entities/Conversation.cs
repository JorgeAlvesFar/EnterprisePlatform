using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class Conversation : Entity
{
    [Column("OrganizationId")]
    public Organization? Organization { get; set; }
    public string Kind { get; set; } = "Direct";
    public string? Title { get; set; }
}
