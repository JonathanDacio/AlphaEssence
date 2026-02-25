using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Route("painel")]
    [Area("Admin")]
public class PainelController : Controller
    {
        private readonly AlphaEssence.Infrastructure.Persistence.AlphaEssenceContext _context;

        public PainelController(AlphaEssence.Infrastructure.Persistence.AlphaEssenceContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Roteador central. Redireciona o usuÃ¡rio para o dashboard correto baseado em sua Role.
        /// </summary>
        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            if (User.IsInRole("Administrador"))
            {
                return RedirectToAction(nameof(Admin));
            }
            if (User.IsInRole("Gerente"))
            {
                return RedirectToAction(nameof(Gerente));
            }
            
            // UsuÃ¡rio comum vai para o Perfil ou HistÃ³rico
            return RedirectToAction("Index", "Usuario", new { area = "" });
        }

        [HttpGet]
        [Route("admin")]
        [Authorize(Policy = "PodeVisualizarDashboard")]
        public async Task<IActionResult> Admin()
        {
            // Calcular Vendas, Custo e Lucro
            // Nota: Para cÃ¡lculo de custo preciso, idealmente o snapshot do custo deveria ser salvo no PedidoItem.
            // Aqui usaremos o Custo ATUAL do produto * Quantidade vendida como aproximaÃ§Ã£o, baseada no requisito.
            
            var vendas = await _context.Pedidos
                .Include(p => p.Itens)
                .ToListAsync();

            decimal totalVendas = 0;
            decimal totalCusto = 0;
            int produtosVendidos = 0;

            var produtosIds = vendas.SelectMany(v => v.Itens).Select(i => i.ProdutoId).Distinct().ToList();
            var produtos = await _context.Suplementos.Where(p => produtosIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

            foreach (var pedido in vendas)
            {
                totalVendas += pedido.Total;
                foreach (var item in pedido.Itens)
                {
                    produtosVendidos += item.Quantidade;
                    if (produtos.TryGetValue(item.ProdutoId, out var prod))
                    {
                        totalCusto += prod.Custo * item.Quantidade;
                    }
                }
            }

            var vm = new AlphaEssence.Web.Models.AdminDashboardVm
            {
                TotalVendas = totalVendas,
                TotalCusto = totalCusto,
                Lucro = totalVendas - totalCusto,
                ProdutosVendidos = produtosVendidos
            };

            return View(vm);
        }

        [HttpGet]
        [Route("gerente")]
        [Authorize(Policy = "PodeVisualizarDashboard")]
        public IActionResult Gerente()
        {
            return View();
        }
    }
}
