using System;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;

namespace AlphaEssence.Infrastructure.Services
{
    /// <summary>Serviço de checkout — orquestra criação de pedido via IOrderService.</summary>
    public class CheckoutService : ICheckoutService
    {
        private readonly IOrderService _orderService;

        public CheckoutService(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<CheckoutResult> ProcessarCheckoutAsync(CheckoutRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
                return new CheckoutResult { Sucesso = false, MensagemErro = "Usuário não identificado." };

            if (request.Itens == null || request.Itens.Count == 0)
                return new CheckoutResult { Sucesso = false, MensagemErro = "Carrinho vazio." };

            try
            {
                var orderRecord = new OrderRecord
                {
                    UserId = request.UserId,
                    Timestamp = DateTime.UtcNow,
                    Total = request.Total,
                    Endereco = request.Endereco,
                    Numero = request.Numero,
                    Cep = request.Cep,
                    Cidade = request.Cidade,
                    Estado = request.Estado.ToUpperInvariant(),
                    MetodoPagamento = request.MetodoPagamento,
                    Items = request.Itens.Select(i => new OrderItem
                    {
                        ProdutoId = i.ProdutoId,
                        Nome = i.Nome,
                        Quantidade = i.Quantidade,
                        PrecoUnitario = i.PrecoUnitario
                    }).ToList()
                };

                await _orderService.AddAsync(orderRecord);

                return new CheckoutResult
                {
                    Sucesso = true,
                    PedidoId = orderRecord.Id
                };
            }
            catch (Exception ex)
            {
                return new CheckoutResult
                {
                    Sucesso = false,
                    MensagemErro = "Erro ao processar pedido: " + ex.Message
                };
            }
        }
    }
}
