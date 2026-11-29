using EnterprisePlatform.Domain.Entities.Base;

namespace EnterprisePlatform.Domain.Entities;

public class Organization : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "active";
}
