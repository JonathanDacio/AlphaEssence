using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlphaEssence.Application.Interfaces
{
    /// <summary>Contrato de repositório de estoque.</summary>
    public interface IEstoqueRepository
    {
        /// <summary>Decrementa estoque de múltiplos produtos de uma vez.</summary>
        /// <param name="itens">Dicionário: ProdutoId → Quantidade a decrementar.</param>
        Task DecrementarEstoqueAsync(IDictionary<int, int> itens);
    }
}
