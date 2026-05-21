using backend.Models;

namespace backend.Interfaces;

public interface IAtendenteRepository
{
    Task<IEnumerable<Atendente>> GetAllAsync();
    Task<Atendente?> GetByIdAsync(int id);
    Task<Atendente?> GetByUtilizadorAsync(int idUtilizador);
    Task<IEnumerable<Atendente>> GetAtivosAsync();
    Task<Atendente> CreateAsync(Atendente atendente);
    Task<Atendente?> UpdateAsync(int id, Atendente atendente);
    Task<bool> DeleteAsync(int id);
}
