using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using AlphaEssence.Web.Models;
using AlphaEssence.Domain.Entities;
using System.IO;
using System;
using Microsoft.AspNetCore.Http; // For IFormFile

using AlphaEssence.Web.Services;
namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Controller responsÃ¡vel por pÃ¡ginas de produto, navegaÃ§Ã£o por categoria e gestÃ£o de catÃ¡logo.
    /// </summary>
    [Area("Admin")]
public class ProdutoController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IProdutoService _produtoService;
        private readonly IAuditService _auditService;

        public ProdutoController(IProdutoService produtoService, IWebHostEnvironment env, IAuditService auditService)
        {
            _produtoService = produtoService;
            _env = env;
            _auditService = auditService;
        }

        // =================================================================================================
        // ÃREA ADMINISTRATIVA (GESTÃƒO)
        // =================================================================================================

        [HttpGet]
        [Authorize(Policy = "PodeVisualizarProduto")]
        [Route("painel/produtos")]
        public async Task<IActionResult> Gerenciar()
        {
            var produtos = await _produtoService.ObterTodosProdutosAsync();
            return View(produtos);
        }

        [HttpGet]
        [Authorize(Policy = "PodeCriarProduto")]
        [Route("painel/produtos/novo")]
        public IActionResult Criar()
        {
            var vm = new ProdutoCrudVm { ListaCategorias = GetCategorias() };
            return View(vm);
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarProduto")]
        [Route("painel/produtos/novo")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(ProdutoCrudVm vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    vm.ListaCategorias = GetCategorias();
                    return View(vm);
                }

                var novo = new Produto
                {
                    Nome = vm.Nome ?? string.Empty,
                    Descricao = vm.Descricao ?? string.Empty,
                    Preco = vm.Preco,
                    PrecoPix = vm.PrecoPix == 0 ? vm.Preco : vm.PrecoPix,
                    TextoParcelas = vm.TextoParcelas ?? string.Empty,
                    ImagemUrl = vm.ImagemUrl ?? string.Empty,
                    Categoria = vm.Categoria ?? string.Empty,
                    Custo = vm.Custo,
                    Estoque = vm.Estoque
                };

                if (!string.IsNullOrWhiteSpace(vm.BeneficiosInput))
                {
                    novo.Beneficios = vm.BeneficiosInput.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(x => x.Trim())
                                                    .ToList();
                }

                if (vm.ImagensUpload != null) novo.ImagensDb = await ProcessarImagens(vm.ImagensUpload);
                
                await _produtoService.CriarAsync(novo);
                
                await _auditService.AddAsync(new AuditLogEntry
                {
                    UserName = User.Identity?.Name,
                    Role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value,
                    Action = "create_product",
                    Resource = "Produto",
                    Details = novo.Nome
                });

                TempData["Ok"] = "Produto cadastrado com sucesso.";
                return RedirectToAction(nameof(Gerenciar));
            }
            catch(System.Exception ex)
            {
                TempData["Erro"] = $"Erro ao salvar: {ex.Message}";
                vm.ListaCategorias = GetCategorias();
                return View(vm);
            }
        }

        [HttpGet]
        [Authorize(Policy = "PodeEditarProduto")]
        [Route("painel/produtos/editar/{id}")]
        public async Task<IActionResult> Editar(int id)
        {
            var produto = await _produtoService.ObterProdutoPorIdAsync(id);
            if (produto == null) return NotFound();
            var vm = new ProdutoCrudVm
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                ImagemUrl = produto.ImagemUrl,
                Preco = produto.Preco,
                PrecoPix = produto.PrecoPix,
                TextoParcelas = produto.TextoParcelas,
                Categoria = produto.Categoria,
                Custo = produto.Custo,
                Estoque = produto.Estoque,
                ListaCategorias = GetCategorias(),
                ImagensExistentes = produto.ImagensDb,
                BeneficiosInput = (produto.Beneficios != null && produto.Beneficios.Any()) ? string.Join(", ", produto.Beneficios) : string.Empty
            };
            return View(vm);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarProduto")]
        [Route("painel/produtos/editar/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ProdutoCrudVm vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    vm.ListaCategorias = GetCategorias();
                    return View(vm);
                }
                var up = new Produto
                {
                    Id = id,
                    Nome = vm.Nome ?? string.Empty,
                    Descricao = vm.Descricao ?? string.Empty,
                    Preco = vm.Preco,
                    PrecoPix = vm.PrecoPix == 0 ? vm.Preco : vm.PrecoPix,
                    TextoParcelas = vm.TextoParcelas ?? string.Empty,
                    ImagemUrl = vm.ImagemUrl ?? string.Empty,
                    Categoria = vm.Categoria ?? string.Empty,
                    Custo = vm.Custo,
                    Estoque = vm.Estoque
                };

                if (!string.IsNullOrWhiteSpace(vm.BeneficiosInput))
                {
                    up.Beneficios = vm.BeneficiosInput.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(x => x.Trim())
                                                    .ToList();
                }

                if (vm.ImagensUpload != null) up.ImagensDb = await ProcessarImagens(vm.ImagensUpload);

                var ok = await _produtoService.AtualizarAsync(up);
                if (!ok) return NotFound();

                await _auditService.AddAsync(new AuditLogEntry
                {
                    UserName = User.Identity?.Name,
                    Role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value,
                    Action = "update_product",
                    Resource = "Produto",
                    Details = up.Nome
                });

                TempData["Ok"] = "Produto atualizado com sucesso.";
                return RedirectToAction(nameof(Gerenciar));
            }
            catch(System.Exception ex)
            {
               TempData["Erro"] = $"Erro ao atualizar: {ex.Message}";
               vm.ListaCategorias = GetCategorias();
               return View(vm);
            }
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarProduto")]
        [Route("painel/produtos/remover-imagem")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverImagem(int id, int produtoId)
        {
            await _produtoService.RemoverImagemAsync(id);
            return RedirectToAction(nameof(Editar), new { id = produtoId });
        }

        [HttpGet]
        [Authorize(Policy = "PodeExcluirProduto")]
        [Route("painel/produtos/remover/{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            var produto = await _produtoService.ObterProdutoPorIdAsync(id);
            if (produto == null) return NotFound();
            ViewBag.Id = id;
            ViewBag.Nome = produto.Nome;
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "PodeExcluirProduto")]
        [Route("painel/produtos/remover/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverConfirmado(int id)
        {
            var produto = await _produtoService.ObterProdutoPorIdAsync(id);
            var ok = await _produtoService.RemoverAsync(id);
            if (!ok) return NotFound();

            await _auditService.AddAsync(new AuditLogEntry
            {
                UserName = User.Identity?.Name,
                Role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value,
                Action = "delete_product",
                Resource = "Produto",
                Details = produto?.Nome ?? id.ToString()
            });

            TempData["Ok"] = "Produto removido.";
            return RedirectToAction(nameof(Gerenciar));
        }

        // =================================================================================================
        // HELPERS
        // =================================================================================================

        private async Task<List<ProdutoImagem>> ProcessarImagens(List<IFormFile> arquivos)
        {
            var lista = new List<ProdutoImagem>();
            if (arquivos == null || arquivos.Count == 0) return lista;

            foreach (var f in arquivos)
            {
                if (f.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await f.CopyToAsync(ms);
                    lista.Add(new ProdutoImagem
                    {
                        Dados = ms.ToArray(),
                        ContentType = f.ContentType
                    });
                }
            }
            return lista;
        }

        private IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetCategorias()
        {
            return new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
            {
                new("Whey Protein", "WHEY PROTEIN"),
                new("Creatina", "CREATINA"),
                new("PrÃ©-Treino", "PRE TREINO"),
                new("Barras Proteicas", "BARRAS PROTEICAS"),
                new("HipercalÃ³ricos", "HIPERCALORICO"),
                new("TermogÃªnicos", "TERMOGENICOS")
            };
        }
    }
}
