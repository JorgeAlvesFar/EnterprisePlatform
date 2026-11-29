using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IDepartmentRepository
{
    Department? GetById(long id);
}
