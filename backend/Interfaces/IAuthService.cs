using backend.DTOs;

namespace backend.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<bool> RecuperarSenhaAsync(RecuperarSenhaDto dto);
    string GenerateJwtToken(Models.Utilizador utilizador);
}
