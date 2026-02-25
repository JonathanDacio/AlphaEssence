using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    /// <summary>Contrato de repositório de pedidos.</summary>
    public interface IPedidoRepository
    {
        /// <summary>Adiciona um pedido ao banco.</summary>
        Task AddAsync(Pedido pedido);

        /// <summary>Obtém um pedido por Id com itens inclusos.</summary>
        Task<Pedido?> ObterPorIdAsync(int id);

        /// <summary>Lista pedidos de um usuário, ordenados por data decrescente.</summary>
        Task<IReadOnlyList<Pedido>> ListarPorUsuarioAsync(string userId);

        /// <summary>Lista todos os pedidos com itens.</summary>
        Task<IReadOnlyList<Pedido>> ListarTodosAsync();

        /// <summary>Remove todos os pedidos de um usuário (cascade).</summary>
        Task RemoverPorUsuarioAsync(string userId);

        /// <summary>Persiste alterações pendentes.</summary>
        Task SaveChangesAsync();
    }
}
