using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;

namespace AlphaEssence.Infrastructure.Repositories
{
    /// <summary>Repositório de pedidos conectado ao EF Core.</summary>
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AlphaEssenceContext _context;

        public PedidoRepository(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await Task.CompletedTask;
        }

        public async Task<Pedido?> ObterPorIdAsync(int id)
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IReadOnlyList<Pedido>> ListarPorUsuarioAsync(string userId)
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Pedido>> ListarTodosAsync()
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();
        }

        public async Task RemoverPorUsuarioAsync(string userId)
        {
            var pedidos = await _context.Pedidos
                .Where(p => p.UserId == userId)
                .ToListAsync();

            if (pedidos.Count > 0)
            {
                _context.Pedidos.RemoveRange(pedidos);
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
