using backend.Models;

namespace backend.Interfaces;

public interface IRelatorioRepository
{
    Task<IEnumerable<Relatorio>> GetAllAsync();
    Task<Relatorio?> GetByIdAsync(int id);
    Task<IEnumerable<Relatorio>> GetByAdminAsync(int idAdmin);
    Task<Relatorio> CreateAsync(Relatorio relatorio);
}
