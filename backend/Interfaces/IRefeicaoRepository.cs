using backend.Models;

namespace backend.Interfaces;

public interface IRefeicaoRepository
{
    Task<IEnumerable<Refeicao>> GetAllAsync();
    Task<Refeicao?> GetByIdAsync(int id);
    Task<IEnumerable<Refeicao>> GetDisponiveisAsync();
    Task<Refeicao> CreateAsync(Refeicao refeicao);
    Task<Refeicao?> UpdateAsync(int id, Refeicao refeicao);
    Task<bool> DeleteAsync(int id);
}
