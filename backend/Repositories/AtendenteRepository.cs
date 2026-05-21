using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Interfaces;
using backend.Models;

namespace backend.Repositories;

public class AtendenteRepository : IAtendenteRepository
{
    private readonly AppDbContext _context;

    public AtendenteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Atendente>> GetAllAsync()
    {
        return await _context.Atendentes
            .Include(a => a.Utilizador)
            .ToListAsync();
    }

    public async Task<Atendente?> GetByIdAsync(int id)
    {
        return await _context.Atendentes
            .Include(a => a.Utilizador)
            .FirstOrDefaultAsync(a => a.IdAtendente == id);
    }

    public async Task<Atendente?> GetByUtilizadorAsync(int idUtilizador)
    {
        return await _context.Atendentes
            .Include(a => a.Utilizador)
            .FirstOrDefaultAsync(a => a.IdUtilizador == idUtilizador);
    }

    public async Task<IEnumerable<Atendente>> GetAtivosAsync()
    {
        return await _context.Atendentes
            .Include(a => a.Utilizador)
            .Where(a => a.Estado == "ativo")
            .ToListAsync();
    }

    public async Task<Atendente> CreateAsync(Atendente atendente)
    {
        _context.Atendentes.Add(atendente);
        await _context.SaveChangesAsync();
        return atendente;
    }

    public async Task<Atendente?> UpdateAsync(int id, Atendente atendente)
    {
        var existing = await _context.Atendentes.FindAsync(id);
        if (existing == null) return null;

        existing.Turno = atendente.Turno;
        existing.Estado = atendente.Estado;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Atendentes.FindAsync(id);
        if (entity == null) return false;

        _context.Atendentes.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
