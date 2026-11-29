using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDepartmentService _departmentService;
    private readonly IDepartmentValidator _validator;

    public DepartmentsController(IUnitOfWork unitOfWork, IDepartmentService service, IDepartmentValidator validator)
    {
        _unitOfWork = unitOfWork;
        _departmentService = service;
        _validator = validator;
    }

    [HttpGet("{id:long}")]
    public IActionResult GetById(long id)
    {
        var errors = _validator.ValidateGetById(id);
        if (errors.Count > 0)
            return BadRequest(ApiResponse<object?>.Fail("Erros de validação.", errors));

        // Leitura: sem BeginTransaction (padrão Hub).
        _ = _unitOfWork;
        var item = _departmentService.GetById(id);
        if (item is null)
            return NotFound(ApiResponse<object?>.Fail("Department não encontrado."));

        return Ok(ApiResponse<Department>.Ok(item));
    }
}
