using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Interfaces;
using backend.Models;

namespace backend.Repositories;

public class RelatorioRepository : IRelatorioRepository
{
    private readonly AppDbContext _context;

    public RelatorioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Relatorio>> GetAllAsync()
    {
        return await _context.Relatorios
            .Include(r => r.Admin)
            .OrderByDescending(r => r.DataGeracao)
            .ToListAsync();
    }

    public async Task<Relatorio?> GetByIdAsync(int id)
    {
        return await _context.Relatorios
            .Include(r => r.Admin)
            .FirstOrDefaultAsync(r => r.IdRelatorio == id);
    }

    public async Task<IEnumerable<Relatorio>> GetByAdminAsync(int idAdmin)
    {
        return await _context.Relatorios
            .Include(r => r.Admin)
            .Where(r => r.IdAdmin == idAdmin)
            .OrderByDescending(r => r.DataGeracao)
            .ToListAsync();
    }

    public async Task<Relatorio> CreateAsync(Relatorio relatorio)
    {
        _context.Relatorios.Add(relatorio);
        await _context.SaveChangesAsync();
        return relatorio;
    }
}
