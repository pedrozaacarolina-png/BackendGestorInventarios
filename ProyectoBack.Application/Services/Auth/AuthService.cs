using ProyectoBack.Application.DTOs.Auth;

namespace ProyectoBack.Application.Services.Auth;

public class AuthService : IAuthService
{
    public Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        // TODO: implementar lógica de autenticación
        throw new NotImplementedException();
    }
}
