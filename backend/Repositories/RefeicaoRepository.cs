using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Interfaces;
using backend.Models;

namespace backend.Repositories;

public class RefeicaoRepository : IRefeicaoRepository
{
    private readonly AppDbContext _context;

    public RefeicaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Refeicao>> GetAllAsync()
    {
        return await _context.Refeicoes.ToListAsync();
    }

    public async Task<Refeicao?> GetByIdAsync(int id)
    {
        return await _context.Refeicoes.FindAsync(id);
    }

    public async Task<IEnumerable<Refeicao>> GetDisponiveisAsync()
    {
        return await _context.Refeicoes
            .Where(r => r.Disponibilidade && r.Quantidade > 0)
            .ToListAsync();
    }

    public async Task<Refeicao> CreateAsync(Refeicao refeicao)
    {
        _context.Refeicoes.Add(refeicao);
        await _context.SaveChangesAsync();
        return refeicao;
    }

    public async Task<Refeicao?> UpdateAsync(int id, Refeicao refeicao)
    {
        var existing = await _context.Refeicoes.FindAsync(id);
        if (existing == null) return null;

        existing.Nome = refeicao.Nome;
        existing.Descricao = refeicao.Descricao;
        existing.Preco = refeicao.Preco;
        existing.Quantidade = refeicao.Quantidade;
        existing.Disponibilidade = refeicao.Disponibilidade;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Refeicoes.FindAsync(id);
        if (entity == null) return false;

        _context.Refeicoes.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
