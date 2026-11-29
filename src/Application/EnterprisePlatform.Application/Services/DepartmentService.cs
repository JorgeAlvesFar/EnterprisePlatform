using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ILogger<DepartmentService> _logger;

    public DepartmentService(IDepartmentRepository repository, ILogger<DepartmentService> logger)
    {
        _departmentRepository = repository;
        _logger = logger;
    }

    public Department? GetById(long id)
    {
        _logger.LogDebug("[Department.GetById] id={Id}", id);
        return _departmentRepository.GetById(id);
    }
}
