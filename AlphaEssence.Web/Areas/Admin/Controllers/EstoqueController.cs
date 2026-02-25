using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Web.Models;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarEstoque")]
    [Area("Admin")]
public class EstoqueController : Controller
    {
        private readonly IProdutoService _produtoService;
        private readonly IAuditService _auditService;

        public EstoqueController(IProdutoService produtoService, IAuditService auditService)
        {
            _produtoService = produtoService;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var produtos = await _produtoService.ObterTodosProdutosAsync();
            
            var vm = produtos.Select(p => new EstoqueVm
            {
                Id = p.Id,
                Nome = p.Nome,
                ImagemUrl = p.ImagemUrl,
                Categoria = p.Categoria,
                Estoque = p.Estoque,
                Preco = p.Preco
            }).OrderBy(x => x.Nome).ToList();

            return View(vm);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarEstoque")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Atualizar(int id, int novaQuantidade)
        {
            if (novaQuantidade < 0)
            {
                TempData["Erro"] = "A quantidade nÃ£o pode ser negativa.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var produto = await _produtoService.ObterProdutoPorIdAsync(id);
                if (produto == null) return NotFound();

                var oldQtd = produto.Estoque;
                produto.Estoque = novaQuantidade;
                
                await _produtoService.AtualizarAsync(produto);

                // Audit Log
                await _auditService.AddAsync(new AuditLogEntry
                {
                    UserName = User.Identity?.Name,
                    Role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value,
                    Action = "update_stock",
                    Resource = "Produto",
                    Details = $"Estoque de '{produto.Nome}' alterado de {oldQtd} para {novaQuantidade}"
                });
                
                TempData["Ok"] = "Estoque atualizado com sucesso.";
            }
            catch (System.Exception ex)
            {
                TempData["Erro"] = $"Erro ao atualizar estoque: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
