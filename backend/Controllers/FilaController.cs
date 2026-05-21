using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilaController : ControllerBase
{
    private readonly IFilaRepository _filaRepo;
    private readonly IRefeicaoRepository _refeicaoRepo;
    private readonly IAtendenteRepository _atendenteRepo;

    public FilaController(
        IFilaRepository filaRepo,
        IRefeicaoRepository refeicaoRepo,
        IAtendenteRepository atendenteRepo)
    {
        _filaRepo = filaRepo;
        _refeicaoRepo = refeicaoRepo;
        _atendenteRepo = atendenteRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FilaDto>>> GetAll()
    {
        var items = await _filaRepo.GetAllAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("ativas")]
    public async Task<ActionResult<IEnumerable<FilaDto>>> GetAtivas()
    {
        var items = await _filaRepo.GetAtivasAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<FilaDto>>> GetByStatus(string status)
    {
        var items = await _filaRepo.GetByStatusAsync(status);
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FilaDto>> GetById(int id)
    {
        var item = await _filaRepo.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(MapToDto(item));
    }

    [HttpGet("cliente/{idCliente}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<FilaDto>>> GetByCliente(int idCliente)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Users can only view their own queue, admins/attendants can view any
        if (userId != idCliente && userRole != "Administrador" && userRole != "Atendente")
            return Forbid();

        var items = await _filaRepo.GetByClienteAsync(idCliente);
        return Ok(items.Select(MapToDto));
    }

    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<FilaDto>> Create(CreateFilaDto dto)
    {
        var clienteId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var refeicao = await _refeicaoRepo.GetByIdAsync(dto.IdRefeicao);
        if (refeicao == null)
            return BadRequest(new { message = "Refeicao nao encontrada" });

        var numero = await _filaRepo.GetProximoNumeroAsync();
        var hoje = DateTime.UtcNow.ToString("yyyyMMdd");

        var fila = new Fila
        {
            Senha = $"A{hoje}-{numero:D3}",
            Status = "aguardando",
            DataEntrada = DateTime.UtcNow,
            IdCliente = clienteId,
            IdRefeicao = dto.IdRefeicao
        };

        var created = await _filaRepo.CreateAsync(fila);
        return CreatedAtAction(nameof(GetById), new { id = created.IdFila }, MapToDto(created));
    }

    [HttpPut("{id}/chamar")]
    [Authorize(Roles = "Atendente,Administrador")]
    public async Task<ActionResult<FilaDto>> ChamarSenha(int id, ChamarSenhaDto dto)
    {
        var fila = await _filaRepo.GetByIdAsync(id);
        if (fila == null) return NotFound();

        if (fila.Status != "aguardando")
            return BadRequest(new { message = "Senha nao esta aguardando" });

        // Look up the atendente by idUtilizador
        var atendente = await _atendenteRepo.GetByUtilizadorAsync(dto.IdUtilizador);
        if (atendente == null)
            return BadRequest(new { message = "Atendente nao encontrado" });

        fila.Status = "chamada";
        fila.HoraChamada = DateTime.UtcNow;
        fila.IdAtendente = atendente.IdAtendente;

        var updated = await _filaRepo.UpdateAsync(id, fila);
        if (updated == null) return NotFound();

        return Ok(MapToDto(updated));
    }

    [HttpPut("{id}/confirmar")]
    [Authorize(Roles = "Atendente,Administrador")]
    public async Task<ActionResult<FilaDto>> ConfirmarAtendimento(int id)
    {
        var fila = await _filaRepo.GetByIdAsync(id);
        if (fila == null) return NotFound();

        if (fila.Status != "chamada")
            return BadRequest(new { message = "Senha nao foi chamada" });

        fila.Status = "atendida";
        fila.HoraAtendimento = DateTime.UtcNow;

        var updated = await _filaRepo.UpdateAsync(id, fila);
        if (updated == null) return NotFound();

        return Ok(MapToDto(updated));
    }

    [HttpPut("{id}/cancelar")]
    [Authorize]
    public async Task<ActionResult<FilaDto>> Cancelar(int id)
    {
        var fila = await _filaRepo.GetByIdAsync(id);
        if (fila == null) return NotFound();

        fila.Status = "cancelada";

        var updated = await _filaRepo.UpdateAsync(id, fila);
        if (updated == null) return NotFound();

        return Ok(MapToDto(updated));
    }

    private static FilaDto MapToDto(Fila f) => new()
    {
        IdFila = f.IdFila,
        Senha = f.Senha,
        Status = f.Status,
        DataEntrada = f.DataEntrada,
        HoraChamada = f.HoraChamada,
        HoraAtendimento = f.HoraAtendimento,
        IdCliente = f.IdCliente,
        NomeCliente = f.Cliente?.Nome ?? "",
        IdRefeicao = f.IdRefeicao,
        NomeRefeicao = f.Refeicao?.Nome ?? "",
        DescricaoRefeicao = f.Refeicao?.Descricao,
        PrecoRefeicao = f.Refeicao?.Preco ?? 0,
        QuantidadeRefeicao = f.Refeicao?.Quantidade ?? 0,
        IdAtendente = f.IdAtendente,
        NomeAtendente = f.Atendente?.Utilizador?.Nome
    };
}
