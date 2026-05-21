using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class UtilizadoresController : ControllerBase
{
    private readonly IUtilizadorRepository _repo;

    public UtilizadoresController(IUtilizadorRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UtilizadorDto>>> GetAll()
    {
        var users = await _repo.GetAllAsync();
        return Ok(users.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UtilizadorDto>> GetById(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();
        return Ok(MapToDto(user));
    }

    [HttpGet("tipo/{tipo}")]
    public async Task<ActionResult<IEnumerable<UtilizadorDto>>> GetByTipo(string tipo)
    {
        var users = await _repo.GetByTipoAsync(tipo);
        return Ok(users.Select(MapToDto));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UtilizadorDto>> Update(int id, UpdateUtilizadorDto dto)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return NotFound();

        if (dto.Nome != null) user.Nome = dto.Nome;
        if (dto.Telefone != null) user.Telefone = dto.Telefone;
        if (dto.Idioma != null) user.Idioma = dto.Idioma;
        if (dto.Tema != null) user.Tema = dto.Tema;

        var updated = await _repo.UpdateAsync(id, user);
        if (updated == null) return NotFound();

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _repo.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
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
