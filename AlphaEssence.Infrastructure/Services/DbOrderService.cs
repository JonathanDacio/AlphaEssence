using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Infrastructure.Services
{
    public class DbOrderService : IOrderService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IEstoqueRepository _estoqueRepository;

        public DbOrderService(IPedidoRepository pedidoRepository, IEstoqueRepository estoqueRepository)
        {
            _pedidoRepository = pedidoRepository;
            _estoqueRepository = estoqueRepository;
        }

        public async Task AddAsync(OrderRecord order)
        {
            var brasiliaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            var horarioBrasilia = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, brasiliaTimeZone);
            
            var p = new Pedido
            {
                UserId = order.UserId,
                DataPedido = order.Timestamp == default ? horarioBrasilia : order.Timestamp,
                Total = order.Total,
                Endereco = order.Endereco,
                Numero = order.Numero,
                Cep = order.Cep,
                Cidade = order.Cidade,
                Estado = order.Estado,
                MetodoPagamento = order.MetodoPagamento,
                Itens = order.Items.Select(i => new PedidoItem
                {
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Nome,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList()
            };

            // Decrementar estoque via repositório
            var estoqueDelta = order.Items
                .GroupBy(i => i.ProdutoId)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantidade));
            await _estoqueRepository.DecrementarEstoqueAsync(estoqueDelta);

            await _pedidoRepository.AddAsync(p);
            await _pedidoRepository.SaveChangesAsync();
            
            order.Id = p.Id;
        }

        public async Task<IReadOnlyList<OrderRecord>> GetByUserAsync(string userId)
        {
            var entities = await _pedidoRepository.ListarPorUsuarioAsync(userId);

            var dtos = entities.Select(e => new OrderRecord
            {
                Id = e.Id,
                UserId = e.UserId,
                Timestamp = e.DataPedido,
                Total = e.Total,
                Endereco = e.Endereco,
                Numero = e.Numero,
                Cep = e.Cep,
                Cidade = e.Cidade,
                Estado = e.Estado,
                MetodoPagamento = e.MetodoPagamento,
                Items = e.Itens.Select(i => new OrderItem
                {
                    ProdutoId = i.ProdutoId,
                    Nome = i.NomeProduto,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList()
            }).ToList();

            return dtos;
        }
    }
}
