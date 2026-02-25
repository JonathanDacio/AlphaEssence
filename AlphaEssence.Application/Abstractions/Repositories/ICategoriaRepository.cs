using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> ListarTodasAsync();
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<Categoria> CriarAsync(Categoria categoria);
    Task<bool> AtualizarAsync(Categoria categoria);
    Task<bool> RemoverAsync(int id);
}
