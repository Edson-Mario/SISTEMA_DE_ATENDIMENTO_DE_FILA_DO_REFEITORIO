using backend.Models;

namespace backend.Interfaces;

public interface IUtilizadorRepository
{
    Task<IEnumerable<Utilizador>> GetAllAsync();
    Task<Utilizador?> GetByIdAsync(int id);
    Task<Utilizador?> GetByEmailAsync(string email);
    Task<IEnumerable<Utilizador>> GetByTipoAsync(string tipo);
    Task<Utilizador> CreateAsync(Utilizador utilizador);
    Task<Utilizador?> UpdateAsync(int id, Utilizador utilizador);
    Task<bool> DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email);
}
