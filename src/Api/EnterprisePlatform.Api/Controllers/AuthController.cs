using System.Security.Claims;
using EnterprisePlatform.Api.Contracts.Requests;
using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Application.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IAuthValidator _validator;

    public AuthController(IAuthService authService, IAuthValidator validator)
    {
        _authService = authService;
        _validator = validator;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var errors = _validator.ValidateLogin(request);
        if (errors.Count > 0)
            return BadRequest(ApiResponse<object?>.Fail("Erros de validação.", errors));

        var result = _authService.Login(request.Email, request.Password);
        if (result is null)
            return Unauthorized(ApiResponse<object?>.Fail("E-mail ou senha inválidos."));

        return Ok(ApiResponse<LoginResult>.Ok(result, "Login realizado."));
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        if (!long.TryParse(sub, out var userId))
            return Unauthorized(ApiResponse<object?>.Fail("Token inválido."));

        var user = _authService.GetCurrentUser(userId);
        if (user is null)
            return Unauthorized(ApiResponse<object?>.Fail("Sessão inválida."));

        return Ok(ApiResponse<AuthUserDto>.Ok(user));
    }
}
