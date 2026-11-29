using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class User : Entity
{
    [Column("OrganizationId")]
    public Organization? Organization { get; set; }

    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Status { get; set; } = "active";
}
