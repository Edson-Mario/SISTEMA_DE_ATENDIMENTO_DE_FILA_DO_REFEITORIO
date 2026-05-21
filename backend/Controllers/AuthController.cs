using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.DTOs;
using backend.Interfaces;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUtilizadorRepository _utilizadorRepo;

    public AuthController(IAuthService authService, IUtilizadorRepository utilizadorRepo)
    {
        _authService = authService;
        _utilizadorRepo = utilizadorRepo;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (result == null)
            return BadRequest(new { message = "Email ja esta em uso" });

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result == null)
            return Unauthorized(new { message = "Email ou senha incorretos" });

        return Ok(result);
    }

    [HttpPost("recuperar-senha")]
    public async Task<IActionResult> RecuperarSenha(RecuperarSenhaDto dto)
    {
        var result = await _authService.RecuperarSenhaAsync(dto);
        if (!result)
            return NotFound(new { message = "Email nao encontrado" });

        return Ok(new { message = "Instrucoes de recuperacao enviadas para o email" });
    }

    [HttpPost("redefinir-senha")]
    public async Task<IActionResult> RedefinirSenha(AlterarSenhaDto dto)
    {
        var user = await _utilizadorRepo.GetByEmailAsync(dto.Email);
        if (user == null)
            return NotFound(new { message = "Email nao encontrado" });

        user.Senha = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
        await _utilizadorRepo.UpdateAsync(user.IdUtilizador, user);

        return Ok(new { message = "Senha redefinida com sucesso" });
    }

    [HttpGet("perfil/{id}")]
    [Authorize]
    public async Task<ActionResult<UtilizadorDto>> GetPerfil(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Users can only view their own profile, admins can view any
        if (userId != id && userRole != "Administrador")
            return Forbid();

        var user = await _utilizadorRepo.GetByIdAsync(id);
        if (user == null) return NotFound();

        return Ok(new UtilizadorDto
        {
            IdUtilizador = user.IdUtilizador,
            Nome = user.Nome,
            Email = user.Email,
            Telefone = user.Telefone,
            TipoUsuario = user.TipoUsuario,
            Idioma = user.Idioma,
            Tema = user.Tema,
            DataCriacao = user.DataCriacao
        });
    }

    [HttpPut("perfil/{id}")]
    [Authorize]
    public async Task<IActionResult> UpdatePerfil(int id, UpdatePerfilDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Users can only update their own profile, admins can update any
        if (userId != id && userRole != "Administrador")
            return Forbid();

        var user = await _utilizadorRepo.GetByIdAsync(id);
        if (user == null) return NotFound();

        if (dto.Nome != null) user.Nome = dto.Nome;
        if (dto.Telefone != null) user.Telefone = dto.Telefone;
        if (dto.Idioma != null) user.Idioma = dto.Idioma;
        if (dto.Tema != null) user.Tema = dto.Tema;

        var updated = await _utilizadorRepo.UpdateAsync(id, user);
        if (updated == null) return NotFound();

        return Ok(new UtilizadorDto
        {
            IdUtilizador = updated.IdUtilizador,
            Nome = updated.Nome,
            Email = updated.Email,
            Telefone = updated.Telefone,
            TipoUsuario = updated.TipoUsuario,
            Idioma = updated.Idioma,
            Tema = updated.Tema,
            DataCriacao = updated.DataCriacao
        });
    }
}
