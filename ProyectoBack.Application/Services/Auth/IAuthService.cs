using ProyectoBack.Application.DTOs.Auth;

namespace ProyectoBack.Application.Services.Auth;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
}
