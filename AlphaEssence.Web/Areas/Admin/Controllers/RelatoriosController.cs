using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Web.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Infrastructure.Entities;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarRelatorios")]
    [Route("painel/relatorios")]
    [Area("Admin")]
public class RelatoriosController : Controller
    {
        private readonly AlphaEssenceContext _context;

        public RelatoriosController(AlphaEssenceContext context)
        {
            _context = context;
        }

        [HttpGet("financeiro")]
        public async Task<IActionResult> Financeiro(string periodo = "Dia")
        {
            var vm = new RelatorioFinanceiroVm { Periodo = periodo };
            var now = DateTime.Now;

            // 1. Fetch Orders based on period
            IQueryable<AlphaEssence.Domain.Entities.Pedido> query = _context.Pedidos
                .Include(p => p.Itens)
                .Where(p => p.Status != "Cancelado"); // Ignore cancelled

            if (periodo == "Dia")
            {
                query = query.Where(p => p.DataPedido.Date == now.Date);
            }
            else if (periodo == "Mes")
            {
                query = query.Where(p => p.DataPedido.Month == now.Month && p.DataPedido.Year == now.Year);
            }
            else if (periodo == "Ano")
            {
                query = query.Where(p => p.DataPedido.Year == now.Year);
            }

            var pedidos = await query.ToListAsync();

            // 2. Fetch Products for Cost calculation
            var prodIds = pedidos.SelectMany(p => p.Itens).Select(i => i.ProdutoId).Distinct().ToList();
            var produtos = await _context.Suplementos.Where(p => prodIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

            // 3. Aggregate Data
            var dadosAgregados = new Dictionary<string, (decimal Vendas, decimal Custo)>();

            // Initialize keys to ensure continuous axis
            if (periodo == "Dia")
            {
                for (int i = 0; i <= 23; i++) dadosAgregados[i.ToString("D2") + "h"] = (0, 0);
            }
            else if (periodo == "Mes")
            {
                // Mostrar apenas atÃ© o dia atual do mÃªs
                int ultimoDia = now.Day;
                for (int i = 1; i <= ultimoDia; i++) dadosAgregados[i.ToString("D2")] = (0, 0);
            }
            else if (periodo == "Ano")
            {
                var meses = System.Globalization.DateTimeFormatInfo.CurrentInfo.AbbreviatedMonthNames;
                // Mostrar apenas atÃ© o mÃªs atual
                for (int i = 0; i < now.Month; i++) dadosAgregados[meses[i]] = (0, 0);
            }

            foreach (var p in pedidos)
            {
                string key = "";
                if (periodo == "Dia") key = p.DataPedido.Hour.ToString("D2") + "h";
                else if (periodo == "Mes") key = p.DataPedido.Day.ToString("D2");
                else if (periodo == "Ano") key = System.Globalization.DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(p.DataPedido.Month);

                if (!dadosAgregados.ContainsKey(key)) continue; // Should catch all initialized keys

                decimal custoPedido = 0;
                foreach(var item in p.Itens)
                {
                    if (produtos.TryGetValue(item.ProdutoId, out var prod))
                    {
                        custoPedido += prod.Custo * item.Quantidade;
                    }
                }

                var current = dadosAgregados[key];
                dadosAgregados[key] = (current.Vendas + p.Total, current.Custo + custoPedido);
            }

            // 4. Fill ViewModel
            foreach (var kvp in dadosAgregados)
            {
                vm.Labels.Add(kvp.Key);
                vm.DadosVendas.Add(kvp.Value.Vendas);
                vm.DadosCusto.Add(kvp.Value.Custo);
                vm.DadosLucro.Add(kvp.Value.Vendas - kvp.Value.Custo);
            }

            vm.TotalLucroPeriodo = vm.DadosLucro.Sum();

            return View(vm);
        }

        [HttpGet("detalhe-periodo")]
        public async Task<IActionResult> DetalhePeriodo(string periodo, string label)
        {
            var vm = new RelatorioDetalhePeriodoVm 
            { 
                Periodo = periodo, 
                Label = label 
            };
            
            var now = DateTime.Now;
            
            // Filtrar pedidos baseado no perÃ­odo e label
            IQueryable<AlphaEssence.Domain.Entities.Pedido> query = _context.Pedidos
                .Include(p => p.Itens)
                .Where(p => p.Status != "Cancelado");
            
            // Aplicar filtro especÃ­fico baseado no perÃ­odo e label
            if (periodo == "Dia")
            {
                int hora = int.Parse(label.Replace("h", ""));
                query = query.Where(p => 
                    p.DataPedido.Date == now.Date && 
                    p.DataPedido.Hour == hora);
                vm.DescricaoPeriodo = $"{now:dd 'de' MMMM 'de' yyyy} - {hora}h";
            }
            else if (periodo == "Mes")
            {
                int dia = int.Parse(label);
                query = query.Where(p => 
                    p.DataPedido.Month == now.Month && 
                    p.DataPedido.Year == now.Year && 
                    p.DataPedido.Day == dia);
                vm.DescricaoPeriodo = $"{dia} de {now:MMMM 'de' yyyy}";
            }
            else if (periodo == "Ano")
            {
                var meses = System.Globalization.DateTimeFormatInfo.CurrentInfo.AbbreviatedMonthNames;
                int mes = Array.IndexOf(meses, label) + 1;
                query = query.Where(p => 
                    p.DataPedido.Year == now.Year && 
                    p.DataPedido.Month == mes);
                vm.DescricaoPeriodo = $"{label} de {now.Year}";
            }
            
            var pedidos = await query.OrderByDescending(p => p.DataPedido).ToListAsync();
            
            // Buscar produtos para obter custos
            var prodIds = pedidos.SelectMany(p => p.Itens).Select(i => i.ProdutoId).Distinct();
            var produtos = await _context.Suplementos
                .Where(p => prodIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);
            
            // Load users manually since Pedido doesn't have an AppUser navigation property
            var userIds = pedidos.Select(p => p.UserId).Where(uid => !string.IsNullOrEmpty(uid)).Distinct().ToList();
            var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

            // Montar ViewModels
            foreach (var pedido in pedidos)
            {
                var userInfo = users.TryGetValue(pedido.UserId, out var usr) ? usr : null;
                var pedidoVm = new PedidoDetalheVm
                {
                    PedidoId = pedido.Id,
                    DataPedido = pedido.DataPedido,
                    NomeUsuario = userInfo?.UserName ?? "Usuário Desconhecido",
                    EmailUsuario = userInfo?.Email ?? "",
                    TotalPedido = pedido.Total
                };
                
                foreach (var item in pedido.Itens)
                {
                    decimal custoUnit = produtos.TryGetValue(item.ProdutoId, out var prod) 
                        ? prod.Custo 
                        : 0;
                    
                    var itemVm = new ItemDetalheVm
                    {
                        NomeProduto = item.NomeProduto,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = item.PrecoUnitario,
                        CustoUnitario = custoUnit,
                        SubtotalVenda = item.PrecoUnitario * item.Quantidade,
                        SubtotalCusto = custoUnit * item.Quantidade,
                        LucroItem = (item.PrecoUnitario - custoUnit) * item.Quantidade
                    };
                    
                    pedidoVm.Itens.Add(itemVm);
                    pedidoVm.CustoPedido += itemVm.SubtotalCusto;
                }
                
                pedidoVm.LucroPedido = pedidoVm.TotalPedido - pedidoVm.CustoPedido;
                vm.Pedidos.Add(pedidoVm);
            }
            
            vm.TotalVendas = vm.Pedidos.Sum(p => p.TotalPedido);
            vm.TotalCusto = vm.Pedidos.Sum(p => p.CustoPedido);
            vm.TotalLucro = vm.TotalVendas - vm.TotalCusto;
            
            return View(vm);
        }
    }
}

