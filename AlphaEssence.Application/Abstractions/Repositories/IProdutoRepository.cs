using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    /// <summary>Contrato de repositório de produtos.</summary>
    public interface IProdutoRepository
    {
        /// <summary>Lista produtos do catálogo.</summary>
        /// <returns>Coleção de produtos.</returns>
        Task<IEnumerable<Produto>> ListarAsync();

        /// <summary>Obtém um produto por Id.</summary>
        /// <param name="id">Identificador do produto.</param>
        /// <returns>Produto ou null.</returns>
        Task<Produto?> ObterPorIdAsync(int id);

        /// <summary>Cria um novo produto.</summary>
        /// <param name="novo">Dados do produto.</param>
        /// <returns>Produto criado.</returns>
        Task<Produto> CriarAsync(Produto novo);

        /// <summary>Atualiza um produto existente.</summary>
        /// <param name="produto">Novos valores.</param>
        /// <returns>True se ok.</returns>
        Task<bool> AtualizarAsync(Produto produto);

        /// <summary>Remove um produto por Id.</summary>
        /// <param name="id">Identificador.</param>
        /// <returns>True se ok.</returns>
        Task<bool> RemoverAsync(int id);

        Task<bool> RemoverImagemAsync(int id);
    }
}
