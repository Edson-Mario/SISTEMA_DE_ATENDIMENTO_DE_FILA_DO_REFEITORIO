using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Interfaces;
using backend.Models;

namespace backend.Repositories;

public class FilaRepository : IFilaRepository
{
    private readonly AppDbContext _context;

    public FilaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Fila>> GetAllAsync()
    {
        return await _context.Filas
            .Include(f => f.Cliente)
            .Include(f => f.Refeicao)
            .Include(f => f.Atendente)
                .ThenInclude(a => a!.Utilizador)
            .OrderByDescending(f => f.DataEntrada)
            .ToListAsync();
    }

    public async Task<Fila?> GetByIdAsync(int id)
    {
        return await _context.Filas
            .Include(f => f.Cliente)
            .Include(f => f.Refeicao)
            .Include(f => f.Atendente)
                .ThenInclude(a => a!.Utilizador)
            .FirstOrDefaultAsync(f => f.IdFila == id);
    }

    public async Task<IEnumerable<Fila>> GetByStatusAsync(string status)
    {
        return await _context.Filas
            .Include(f => f.Cliente)
            .Include(f => f.Refeicao)
            .Include(f => f.Atendente)
                .ThenInclude(a => a!.Utilizador)
            .Where(f => f.Status == status)
            .OrderBy(f => f.DataEntrada)
            .ToListAsync();
    }

    public async Task<IEnumerable<Fila>> GetByClienteAsync(int idCliente)
    {
        return await _context.Filas
            .Include(f => f.Cliente)
            .Include(f => f.Refeicao)
            .Include(f => f.Atendente)
                .ThenInclude(a => a!.Utilizador)
            .Where(f => f.IdCliente == idCliente)
            .OrderByDescending(f => f.DataEntrada)
            .ToListAsync();
    }

    public async Task<Fila?> GetBySenhaAsync(string senha)
    {
        return await _context.Filas
            .Include(f => f.Cliente)
            .Include(f => f.Refeicao)
            .Include(f => f.Atendente)
                .ThenInclude(a => a!.Utilizador)
            .FirstOrDefaultAsync(f => f.Senha == senha);
    }

    public async Task<Fila> CreateAsync(Fila fila)
    {
        _context.Filas.Add(fila);
        await _context.SaveChangesAsync();
        return await GetByIdAsync(fila.IdFila) ?? fila;
    }

    public async Task<Fila?> UpdateAsync(int id, Fila fila)
    {
        var existing = await _context.Filas.FindAsync(id);
        if (existing == null) return null;

        existing.Status = fila.Status;
        existing.HoraChamada = fila.HoraChamada;
        existing.HoraAtendimento = fila.HoraAtendimento;
        existing.IdAtendente = fila.IdAtendente;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Filas.FindAsync(id);
        if (entity == null) return false;

        _context.Filas.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetProximoNumeroAsync()
    {
        var hoje = DateTime.UtcNow.Date;
        var count = await _context.Filas
            .CountAsync(f => f.DataEntrada.Date == hoje);
        return count + 1;
    }

    public async Task<IEnumerable<Fila>> GetAtivasAsync()
    {
        return await _context.Filas
            .Include(f => f.Cliente)
            .Include(f => f.Refeicao)
            .Include(f => f.Atendente)
                .ThenInclude(a => a!.Utilizador)
            .Where(f => f.Status == "aguardando" || f.Status == "chamada")
            .OrderBy(f => f.DataEntrada)
            .ToListAsync();
    }
}
