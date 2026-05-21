using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public class AuthService : IAuthService
{
    private readonly IUtilizadorRepository _utilizadorRepo;
    private readonly IConfiguration _config;

    public AuthService(IUtilizadorRepository utilizadorRepo, IConfiguration config)
    {
        _utilizadorRepo = utilizadorRepo;
        _config = config;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        if (await _utilizadorRepo.EmailExistsAsync(dto.Email))
            return null;

        var utilizador = new Utilizador
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Telefone = dto.Telefone,
            TipoUsuario = dto.TipoUsuario ?? "Cliente",
            Idioma = "pt",
            Tema = "light",
            DataCriacao = DateTime.UtcNow
        };

        var created = await _utilizadorRepo.CreateAsync(utilizador);
        var token = GenerateJwtToken(created);

        return new AuthResponseDto
        {
            Token = token,
            Expiracao = DateTime.UtcNow.AddHours(24),
            Utilizador = MapToDto(created)
        };
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var utilizador = await _utilizadorRepo.GetByEmailAsync(dto.Email);
        if (utilizador == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, utilizador.Senha))
            return null;

        var token = GenerateJwtToken(utilizador);

        return new AuthResponseDto
        {
            Token = token,
            Expiracao = DateTime.UtcNow.AddHours(24),
            Utilizador = MapToDto(utilizador)
        };
    }

    public async Task<bool> RecuperarSenhaAsync(RecuperarSenhaDto dto)
    {
        var utilizador = await _utilizadorRepo.GetByEmailAsync(dto.Email);
        return utilizador != null;
    }

    public string GenerateJwtToken(Utilizador utilizador)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "SistemaAtendimentoSecretKey2024VeryLong!"));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilizador.IdUtilizador.ToString()),
            new(ClaimTypes.Name, utilizador.Nome),
            new(ClaimTypes.Email, utilizador.Email),
            new(ClaimTypes.Role, utilizador.TipoUsuario)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "SistemaAtendimento",
            audience: _config["Jwt:Audience"] ?? "SistemaAtendimento",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UtilizadorDto MapToDto(Utilizador u) => new()
    {
        IdUtilizador = u.IdUtilizador,
        Nome = u.Nome,
        Email = u.Email,
        Telefone = u.Telefone,
        TipoUsuario = u.TipoUsuario,
        Idioma = u.Idioma,
        Tema = u.Tema,
        DataCriacao = u.DataCriacao
    };
}
