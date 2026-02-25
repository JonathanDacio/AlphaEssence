using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Infrastructure.Services;

public class VendasService : IVendasService
{
    private readonly AlphaEssenceContext _context;

    public VendasService(AlphaEssenceContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryStatDto>> ObterEstatisticasPorCategoriaAsync()
    {
        return await _context.Suplementos
            .Include(s => s.Categoria)
            .GroupBy(s => s.Categoria != null ? s.Categoria.Nome : "Sem Categoria")
            .Select(g => new CategoryStatDto
            {
                Categoria = g.Key,
                Qty = g.Count()
            })
            .ToListAsync();
    }

    public async Task<List<SaleStatDto>> ObterEstatisticasVendasAsync(string period)
    {
        var now = DateTime.UtcNow;
        var pedidos = await _context.Pedidos
            .Include(p => p.Itens)
            .ToListAsync();

        var produtoIds = pedidos.SelectMany(p => p.Itens).Select(i => i.ProdutoId).Distinct().ToList();
        var custos = await _context.Suplementos
            .Where(s => produtoIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Custo);

        var result = new List<SaleStatDto>();

        if (period.Equals("Dia", StringComparison.OrdinalIgnoreCase))
        {
            var today = now.Date;
            var pedidosHoje = pedidos.Where(p => p.DataPedido.Date == today).ToList();

            for (int h = 0; h <= 23; h++)
            {
                var itensHora = pedidosHoje
                    .Where(p => p.DataPedido.Hour == h)
                    .SelectMany(p => p.Itens)
                    .ToList();

                decimal vendas = itensHora.Sum(i => i.PrecoUnitario * i.Quantidade);
                decimal custo = itensHora.Sum(i => custos.GetValueOrDefault(i.ProdutoId) * i.Quantidade);

                result.Add(new SaleStatDto
                {
                    Label = $"{h:D2}h",
                    Vendas = vendas,
                    Custo = custo,
                    Period = h
                });
            }
        }
        else if (period.Equals("Mes", StringComparison.OrdinalIgnoreCase))
        {
            var pedidosMes = pedidos
                .Where(p => p.DataPedido.Year == now.Year && p.DataPedido.Month == now.Month)
                .ToList();

            int days = DateTime.DaysInMonth(now.Year, now.Month);
            for (int d = 1; d <= days; d++)
            {
                var itensDia = pedidosMes
                    .Where(p => p.DataPedido.Day == d)
                    .SelectMany(p => p.Itens)
                    .ToList();

                decimal vendas = itensDia.Sum(i => i.PrecoUnitario * i.Quantidade);
                decimal custo = itensDia.Sum(i => custos.GetValueOrDefault(i.ProdutoId) * i.Quantidade);

                result.Add(new SaleStatDto
                {
                    Label = d.ToString("D2"),
                    Vendas = vendas,
                    Custo = custo,
                    Period = d
                });
            }
        }
        else if (period.Equals("Ano", StringComparison.OrdinalIgnoreCase))
        {
            var pedidosAno = pedidos
                .Where(p => p.DataPedido.Year == now.Year)
                .ToList();

            for (int m = 1; m <= 12; m++)
            {
                var itensMes = pedidosAno
                    .Where(p => p.DataPedido.Month == m)
                    .SelectMany(p => p.Itens)
                    .ToList();

                decimal vendas = itensMes.Sum(i => i.PrecoUnitario * i.Quantidade);
                decimal custo = itensMes.Sum(i => custos.GetValueOrDefault(i.ProdutoId) * i.Quantidade);

                string[] meses = ["", "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez"];

                result.Add(new SaleStatDto
                {
                    Label = meses[m],
                    Vendas = vendas,
                    Custo = custo,
                    Period = m
                });
            }
        }

        return result;
    }
}
