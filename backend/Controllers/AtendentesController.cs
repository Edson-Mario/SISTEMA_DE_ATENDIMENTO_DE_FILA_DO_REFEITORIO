using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class AtendentesController : ControllerBase
{
    private readonly IAtendenteRepository _repo;
    private readonly IUtilizadorRepository _utilizadorRepo;
    private readonly IAuthService _authService;

    public AtendentesController(IAtendenteRepository repo, IUtilizadorRepository utilizadorRepo, IAuthService authService)
    {
        _repo = repo;
        _utilizadorRepo = utilizadorRepo;
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AtendenteDto>>> GetAll()
    {
        var items = await _repo.GetAllAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("ativos")]
    public async Task<ActionResult<IEnumerable<AtendenteDto>>> GetAtivos()
    {
        var items = await _repo.GetAtivosAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AtendenteDto>> GetById(int id)
    {
        var item = await _repo.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(MapToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<AtendenteDto>> Create(CreateAtendenteDto dto)
    {
        var user = await _utilizadorRepo.GetByIdAsync(dto.IdUtilizador);
        if (user == null)
            return BadRequest(new { message = "Utilizador nao encontrado" });

        var existing = await _repo.GetByUtilizadorAsync(dto.IdUtilizador);
        if (existing != null)
            return BadRequest(new { message = "Utilizador ja e atendente" });

        var atendente = new Atendente
        {
            IdUtilizador = dto.IdUtilizador,
            Turno = dto.Turno,
            Estado = "ativo"
        };

        var created = await _repo.CreateAsync(atendente);
        return CreatedAtAction(nameof(GetById), new { id = created.IdAtendente }, MapToDto(created));
    }

    [HttpPost("criar-com-utilizador")]
    public async Task<ActionResult<AtendenteDto>> CreateWithUser(CreateAtendenteComUtilizadorDto dto)
    {
        // Check if email already exists
        if (await _utilizadorRepo.EmailExistsAsync(dto.Email))
            return BadRequest(new { message = "Email ja esta em uso" });

        // Create the user as Atendente type
        var utilizador = new Utilizador
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Telefone = dto.Telefone,
            TipoUsuario = "Atendente",
            Idioma = "pt",
            Tema = "light",
            DataCriacao = DateTime.UtcNow
        };

        var createdUser = await _utilizadorRepo.CreateAsync(utilizador);

        // Create the attendant record
        var atendente = new Atendente
        {
            IdUtilizador = createdUser.IdUtilizador,
            Turno = dto.Turno,
            Estado = "ativo"
        };

        var created = await _repo.CreateAsync(atendente);

        // Return the full attendant with user info
        var fullAtendente = await _repo.GetByIdAsync(created.IdAtendente);
        return CreatedAtAction(nameof(GetById), new { id = created.IdAtendente }, MapToDto(fullAtendente!));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AtendenteDto>> Update(int id, UpdateAtendenteDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return NotFound();

        if (dto.Turno != null) existing.Turno = dto.Turno;
        if (dto.Estado != null) existing.Estado = dto.Estado;

        var updated = await _repo.UpdateAsync(id, existing);
        if (updated == null) return NotFound();

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var atendente = await _repo.GetByIdAsync(id);
        if (atendente == null) return NotFound();

        // Delete the attendant record
        var result = await _repo.DeleteAsync(id);
        if (!result) return NotFound();

        // Also delete the associated user
        await _utilizadorRepo.DeleteAsync(atendente.IdUtilizador);

        return NoContent();
    }

    private static AtendenteDto MapToDto(Atendente a) => new()
    {
        IdAtendente = a.IdAtendente,
        IdUtilizador = a.IdUtilizador,
        NomeUtilizador = a.Utilizador?.Nome ?? "",
        EmailUtilizador = a.Utilizador?.Email ?? "",
        Turno = a.Turno,
        Estado = a.Estado
    };
}
