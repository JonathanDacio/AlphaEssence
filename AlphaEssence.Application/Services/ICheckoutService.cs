using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Interfaces
{
    /// <summary>Contrato do serviço de checkout.</summary>
    public interface ICheckoutService
    {
        /// <summary>Processa o checkout: cria pedido e decrementa estoque.</summary>
        Task<CheckoutResult> ProcessarCheckoutAsync(CheckoutRequest request);
    }
}
