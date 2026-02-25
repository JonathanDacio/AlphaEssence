using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Infrastructure.Repositories
{
    /// <summary>Repositório de estoque conectado ao EF Core.</summary>
    public class EstoqueRepository : IEstoqueRepository
    {
        private readonly AlphaEssenceContext _context;

        public EstoqueRepository(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task DecrementarEstoqueAsync(IDictionary<int, int> itens)
        {
            if (itens == null || itens.Count == 0) return;

            var ids = itens.Keys.ToList();
            var produtos = await _context.Suplementos
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            foreach (var (produtoId, quantidade) in itens)
            {
                var prod = produtos.FirstOrDefault(p => p.Id == produtoId);
                if (prod != null)
                {
                    prod.Estoque -= quantidade;
                }
            }
        }
    }
}
