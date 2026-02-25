using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Interfaces
{
    /// <summary>Contrato do serviço de pedidos.</summary>
    public interface IOrderService
    {
        Task AddAsync(OrderRecord order);
        Task<IReadOnlyList<OrderRecord>> GetByUserAsync(string userId);
    }
}
