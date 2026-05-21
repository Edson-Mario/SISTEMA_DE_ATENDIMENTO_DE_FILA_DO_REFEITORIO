using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Interfaces;
using backend.Models;

namespace backend.Repositories;

public class UtilizadorRepository : IUtilizadorRepository
{
    private readonly AppDbContext _context;

    public UtilizadorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Utilizador>> GetAllAsync()
    {
        return await _context.Utilizadores
            .OrderByDescending(u => u.DataCriacao)
            .ToListAsync();
    }

    public async Task<Utilizador?> GetByIdAsync(int id)
    {
        return await _context.Utilizadores.FindAsync(id);
    }

    public async Task<Utilizador?> GetByEmailAsync(string email)
    {
        return await _context.Utilizadores
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<Utilizador>> GetByTipoAsync(string tipo)
    {
        return await _context.Utilizadores
            .Where(u => u.TipoUsuario == tipo)
            .OrderByDescending(u => u.DataCriacao)
            .ToListAsync();
    }

    public async Task<Utilizador> CreateAsync(Utilizador utilizador)
    {
        _context.Utilizadores.Add(utilizador);
        await _context.SaveChangesAsync();
        return utilizador;
    }

    public async Task<Utilizador?> UpdateAsync(int id, Utilizador utilizador)
    {
        var existing = await _context.Utilizadores.FindAsync(id);
        if (existing == null) return null;

        existing.Nome = utilizador.Nome;
        existing.Telefone = utilizador.Telefone;
        existing.Idioma = utilizador.Idioma;
        existing.Tema = utilizador.Tema;
        existing.TipoUsuario = utilizador.TipoUsuario;

        // Update password only if provided (non-empty)
        if (!string.IsNullOrEmpty(utilizador.Senha))
            existing.Senha = utilizador.Senha;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Utilizadores.FindAsync(id);
        if (entity == null) return false;

        _context.Utilizadores.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Utilizadores.AnyAsync(u => u.Email == email);
    }
}
