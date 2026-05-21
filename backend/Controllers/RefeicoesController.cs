using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RefeicoesController : ControllerBase
{
    private readonly IRefeicaoRepository _repo;

    public RefeicoesController(IRefeicaoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RefeicaoDto>>> GetAll()
    {
        var items = await _repo.GetAllAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("disponiveis")]
    public async Task<ActionResult<IEnumerable<RefeicaoDto>>> GetDisponiveis()
    {
        var items = await _repo.GetDisponiveisAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RefeicaoDto>> GetById(int id)
    {
        var item = await _repo.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(MapToDto(item));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<RefeicaoDto>> Create(CreateRefeicaoDto dto)
    {
        var refeicao = new Refeicao
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Quantidade = dto.Quantidade,
            Disponibilidade = dto.Disponibilidade
        };

        var created = await _repo.CreateAsync(refeicao);
        return CreatedAtAction(nameof(GetById), new { id = created.IdRefeicao }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<RefeicaoDto>> Update(int id, UpdateRefeicaoDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return NotFound();

        if (dto.Nome != null) existing.Nome = dto.Nome;
        if (dto.Descricao != null) existing.Descricao = dto.Descricao;
        if (dto.Preco.HasValue) existing.Preco = dto.Preco.Value;
        if (dto.Quantidade.HasValue) existing.Quantidade = dto.Quantidade.Value;
        if (dto.Disponibilidade.HasValue) existing.Disponibilidade = dto.Disponibilidade.Value;

        var updated = await _repo.UpdateAsync(id, existing);
        if (updated == null) return NotFound();

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _repo.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }

    private static RefeicaoDto MapToDto(Refeicao r) => new()
    {
        IdRefeicao = r.IdRefeicao,
        Nome = r.Nome,
        Descricao = r.Descricao,
        Preco = r.Preco,
        Quantidade = r.Quantidade,
        Disponibilidade = r.Disponibilidade
    };
}
