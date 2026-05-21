using backend.Models;

namespace backend.Interfaces;

public interface IFilaRepository
{
    Task<IEnumerable<Fila>> GetAllAsync();
    Task<Fila?> GetByIdAsync(int id);
    Task<IEnumerable<Fila>> GetByStatusAsync(string status);
    Task<IEnumerable<Fila>> GetByClienteAsync(int idCliente);
    Task<Fila?> GetBySenhaAsync(string senha);
    Task<Fila> CreateAsync(Fila fila);
    Task<Fila?> UpdateAsync(int id, Fila fila);
    Task<bool> DeleteAsync(int id);
    Task<int> GetProximoNumeroAsync();
    Task<IEnumerable<Fila>> GetAtivasAsync();
}
