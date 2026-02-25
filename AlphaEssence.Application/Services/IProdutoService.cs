using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    /// <summary>Contrato de catálogo de Produtos.</summary>
    public interface IProdutoService
    {
        /// <summary>Lista produtos para vitrines e listagens.</summary>
        Task<IEnumerable<Produto>> ObterTodosProdutosAsync();

        /// <summary>Obtém produto por identificador.</summary>
        /// <param name="id">Identificador do produto.</param>
        /// <returns>Produto ou null.</returns>
        Task<Produto?> ObterProdutoPorIdAsync(int id);

        /// <summary>Cria produto.</summary>
        /// <param name="novo">Dados.</param>
        /// <returns>Produto.</returns>
        Task<Produto> CriarAsync(Produto novo);

        /// <summary>Atualiza produto.</summary>
        /// <param name="produto">Novos valores.</param>
        /// <returns>True se ok.</returns>
        Task<bool> AtualizarAsync(Produto produto);

        /// <summary>Remove produto por id.</summary>
        /// <param name="id">Identificador.</param>
        /// <returns>True se ok.</returns>
        Task<bool> RemoverAsync(int id);

        Task<bool> RemoverImagemAsync(int id);
    }
}