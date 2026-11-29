using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessageService _messageService;
    private readonly IMessageValidator _validator;

    public MessagesController(IUnitOfWork unitOfWork, IMessageService service, IMessageValidator validator)
    {
        _unitOfWork = unitOfWork;
        _messageService = service;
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
        var item = _messageService.GetById(id);
        if (item is null)
            return NotFound(ApiResponse<object?>.Fail("Message não encontrado."));

        return Ok(ApiResponse<Message>.Ok(item));
    }
}
