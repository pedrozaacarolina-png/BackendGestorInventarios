using Microsoft.AspNetCore.Mvc;
using ProyectoBack.Application.DTOs.Auth;
using ProyectoBack.Application.DTOs.Common;
using ProyectoBack.Application.Services.Auth;

namespace ProyectoBack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        if (result is null)
            return Unauthorized(ApiResponse<LoginResponseDto>.Fail("Credenciales inválidas"));

        return Ok(ApiResponse<LoginResponseDto>.Ok(result, "Login exitoso"));
    }
}
