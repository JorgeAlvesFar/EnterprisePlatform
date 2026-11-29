using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IDepartmentService
{
    Department? GetById(long id);
}
