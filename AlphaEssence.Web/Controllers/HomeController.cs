using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Dtos;
using System.Threading.Tasks;             
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using AlphaEssence.Web.Services;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Web.Models;
using AlphaEssence.Web.Extensions;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Web.Controllers
{
    /// <summary>
    /// Controller público responsável pela navegação principal do site.
    /// </summary>
    /// <remarks>Orquestra autenticação, exibição do catálogo e fluxo de checkout (protótipo).</remarks>
    public class HomeController : Controller
    {
        private readonly IProdutoService _produtoService;
        private readonly Microsoft.AspNetCore.Identity.SignInManager<AlphaEssence.Infrastructure.Entities.AppUser> _signInManager;
        private readonly Microsoft.AspNetCore.Identity.UserManager<AlphaEssence.Infrastructure.Entities.AppUser> _userManager;
        private readonly ICheckoutService _checkoutService;
        private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _env;
        private readonly AlphaEssenceContext _context;

        public HomeController(
            IProdutoService produtoService, 
            Microsoft.AspNetCore.Identity.SignInManager<AlphaEssence.Infrastructure.Entities.AppUser> signInManager,
            Microsoft.AspNetCore.Identity.UserManager<AlphaEssence.Infrastructure.Entities.AppUser> userManager,
            ICheckoutService checkoutService, 
            Microsoft.AspNetCore.Hosting.IWebHostEnvironment env,
            AlphaEssenceContext context)
        {
            _produtoService = produtoService;
            _signInManager = signInManager;
            _userManager = userManager;
            _checkoutService = checkoutService;
            _env = env;
            _context = context;
        }

        public IActionResult Sobre() => View();
        
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var vm = new LoginVm { ReturnUrl = returnUrl };
            var theme = Request.Cookies["theme"];
            ViewData["Theme"] = string.IsNullOrWhiteSpace(theme) ? "dark" : theme;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVm model)
        {
            if (!ModelState.IsValid) return View(model);

            // Login com Identity (Username = Email neste caso)
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);
                return RedirectToAction("Index", "Painel", new { area = "Admin" });
            }
            
            ModelState.AddModelError(string.Empty, "Email ou senha incorretos.");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        /// <summary>Página de acesso negado utilizada por verificações de permissão.</summary>
        public IActionResult AcessoNegado() => View();

        // 5. MODIFIQUE O SEU "CATALOGO()" PARA ISTO:
        /// <summary>Página inicial: carrega lista de produtos para vitrine.</summary>
        public async Task<IActionResult> Index()
        {
            // Carregar banners ativos
            var banners = await _context.Banners
                .Where(b => b.Ativo)
                .OrderBy(b => b.Ordem)
                .ToListAsync();
            ViewBag.Banners = banners;

    // Carregar categorias
    var categorias = await _context.Categorias
        .OrderBy(c => c.Nome)
        .ToListAsync();
    ViewBag.Categorias = categorias;

            // Busca produtos do serviço para renderização da Home.
            var listaDeProdutos = await _produtoService.ObterTodosProdutosAsync();
            foreach(var p in listaDeProdutos) 
            {
                AlphaEssence.Web.Helpers.ProdutoFileSystemHelper.ResolverImagemPrincipal(p, _env);
            }

            // Envia lista para a View "Index.cshtml".
            return View(listaDeProdutos);
        }

        [HttpGet]
        public async Task<IActionResult> Catalogo(string? q)
        {
            var todos = await _produtoService.ObterTodosProdutosAsync();
            foreach(var p in todos) 
            {
                AlphaEssence.Web.Helpers.ProdutoFileSystemHelper.ResolverImagemPrincipal(p, _env);
            }

            IEnumerable<AlphaEssence.Domain.Entities.Produto> resultados = todos;

            if (!string.IsNullOrWhiteSpace(q))
            {
                string queryNorm = NormalizarConsulta(q);
                // Split query into individual tokens/words
                var searchTokens = queryNorm.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

                resultados = todos.Where(p =>
                {
                    var nome = NormalizarTexto(p.Nome);
                    var desc = NormalizarTexto(p.Descricao);
                    var cat  = NormalizarTexto(p.Categoria);
                    var bens = (p.Beneficios ?? new List<string>()).Select(NormalizarTexto).ToList(); // Materialize to list for repeated access

                    // Check if ALL tokens are present in ANY of the fields (Product must match ALL words provided)
                    return searchTokens.All(token => 
                        nome.Contains(token) ||
                        desc.Contains(token) ||
                        cat.Contains(token)  ||
                        bens.Any(b => b.Contains(token))
                    );
                });

                if (!resultados.Any())
                {
                    var corrected = CorrigirConsulta(q, todos);
                    if (!string.Equals(NormalizarConsulta(q), corrected, System.StringComparison.Ordinal))
                    {
                        resultados = todos.Where(p =>
                        {
                            var nome = NormalizarTexto(p.Nome);
                            var desc = NormalizarTexto(p.Descricao);
                            var cat  = NormalizarTexto(p.Categoria);
                            var bens = (p.Beneficios ?? new List<string>()).Select(NormalizarTexto);
                            return nome.Contains(corrected) || desc.Contains(corrected) || cat.Contains(corrected) || bens.Any(b => b.Contains(corrected));
                        });
                    }
                }
            }

            ViewData["Title"] = string.IsNullOrWhiteSpace(q) ? "Catálogo" : $"Resultados para \"{q}\"";
            return View(resultados);
        }

        private static string NormalizarConsulta(string texto)
        {
            texto = RemoverAcentos(texto ?? string.Empty).ToUpperInvariant();
            // Replace non-alphanumeric characters with spaces to handle "PRE-TREINO" vs "PRE TREINO"
            texto = System.Text.RegularExpressions.Regex.Replace(texto, "[^A-Z0-9]+", " ");
            return System.Text.RegularExpressions.Regex.Replace(texto, "\\s+", " ").Trim();
        }

        private static string NormalizarTexto(string? texto)
        {
            texto = RemoverAcentos(texto ?? string.Empty).ToUpperInvariant();
            // Replace non-alphanumeric characters with spaces to handle "PRE-TREINO" vs "PRE TREINO"
            texto = System.Text.RegularExpressions.Regex.Replace(texto, "[^A-Z0-9]+", " ");
            return System.Text.RegularExpressions.Regex.Replace(texto, "\\s+", " ").Trim();
        }

        private static string RemoverAcentos(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto ?? string.Empty;
            var normalized = texto.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();
            foreach (var c in normalized)
            {
                var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat != System.Globalization.UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }

        private static readonly Dictionary<string, string> CorrecoesDominio = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "WHEI", "WHEY" }, { "WHAY", "WHEY" }, { "WEY", "WHEY" },
            { "IPERCALORICO", "HIPERCALORICO" }, { "HIPER CALORICO", "HIPERCALORICO" }, { "HIPER-CALORICO", "HIPERCALORICO" },
            { "TERMOGENICO", "TERMOGENICO" }, { "TERMOGÊNICO", "TERMOGENICO" },
            { "ISOCLEAR", "ISO CLEAR" }, { "ISOCLEARWHEY", "ISO CLEAR" },
            { "ISOLADA", "ISOLADO" }, { "ISOLADAO", "ISOLADO" }
        };

        private static string CorrigirConsulta(string q, IEnumerable<AlphaEssence.Domain.Entities.Produto> produtos)
        {
            var vocab = new HashSet<string>();
            foreach (var p in produtos)
            {
                foreach (var token in Tokenizar(NormalizarTexto(p.Nome))) if (token.Length >= 3) vocab.Add(token);
                foreach (var token in Tokenizar(NormalizarTexto(p.Categoria))) if (token.Length >= 3) vocab.Add(token);

            }
            var dominioExtras = new[] { "WHEY", "CREATINA", "HIPERCALORICO", "PRE", "TREINO", "TERMOGENICO", "BARRAS", "PROTEICAS", "ISO", "CLEAR", "ISOLADO" };
            foreach (var t in dominioExtras) vocab.Add(t);

            var tokens = Tokenizar(NormalizarConsulta(q));
            var corrigidos = new List<string>();
            foreach (var tok in tokens)
            {
                if (string.IsNullOrWhiteSpace(tok)) continue;
                string candidato = tok;
                if (CorrecoesDominio.TryGetValue(tok, out var corr))
                {
                    candidato = NormalizarConsulta(corr);
                }
                else
                {
                    double bestScore = 0.0; string? best = null;
                    foreach (var v in vocab)
                    {
                        var sc = FuzzyScore(v, tok);
                        if (sc > bestScore)
                        {
                            bestScore = sc; best = v;
                        }
                    }
                    if (bestScore >= 0.8 && best != null) candidato = best;
                }
                corrigidos.Add(candidato);
            }
            var corrected = string.Join(" ", corrigidos).Trim();
            return corrected.Length == 0 ? NormalizarConsulta(q) : corrected;
        }

        private static IEnumerable<string> Tokenizar(string texto)
        {
            return System.Text.RegularExpressions.Regex.Split(texto ?? string.Empty, "[^A-Z0-9]+", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                .Where(t => !string.IsNullOrWhiteSpace(t));
        }

        private static int Levenshtein(string a, string b)
        {
            int n = a.Length, m = b.Length;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    d[i, j] = System.Math.Min(System.Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            }
            return d[n, m];
        }

        private static double FuzzyScore(string candidate, string query)
        {
            if (string.IsNullOrEmpty(candidate) || string.IsNullOrEmpty(query)) return 0;
            int dist = Levenshtein(candidate, query);
            int maxLen = System.Math.Max(candidate.Length, query.Length);
            double ratio = 1.0 - (double)dist / System.Math.Max(1, maxLen);
            if (candidate.StartsWith(query)) ratio = System.Math.Max(ratio, 0.9);
            return ratio;
        }
        

        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize]
        /// <summary>Exibe resumo do carrinho no contexto de checkout.</summary>
        public IActionResult Checkout()
        {
            var carrinho = HttpContext.Session.GetObject<CarrinhoViewModel>("CART")
                            ?? new CarrinhoViewModel { Itens = new System.Collections.Generic.List<CarrinhoItemViewModel>() };
            return View(carrinho);
        }

        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public IActionResult Pagamento()
        {
            var carrinho = HttpContext.Session.GetObject<CarrinhoViewModel>("CART")
                            ?? new CarrinhoViewModel { Itens = new System.Collections.Generic.List<CarrinhoItemViewModel>() };
            var vm = new AlphaEssence.Web.Models.PagamentoViewModel { Carrinho = carrinho };
            
            // Auto-fill CEP if previously calculated
            var savedCep = HttpContext.Session.GetString("UserCep");
            if (!string.IsNullOrWhiteSpace(savedCep))
            {
                vm.Cep = savedCep;
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async System.Threading.Tasks.Task<IActionResult> Pagamento(AlphaEssence.Web.Models.PagamentoViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Endereco)) ModelState.AddModelError("Endereco", "Obrigatório");
            if (string.IsNullOrWhiteSpace(model.Numero)) ModelState.AddModelError("Numero", "Obrigatório");
            if (string.IsNullOrWhiteSpace(model.Cep) || model.Cep.Replace("-", "").Length != 8) ModelState.AddModelError("Cep", "CEP inválido");
            if (string.IsNullOrWhiteSpace(model.Cidade)) ModelState.AddModelError("Cidade", "Obrigatório");
            if (string.IsNullOrWhiteSpace(model.Estado) || model.Estado.Length != 2) ModelState.AddModelError("Estado", "UF inválida");

            var carrinho = HttpContext.Session.GetObject<CarrinhoViewModel>("CART")
                            ?? new CarrinhoViewModel { Itens = new System.Collections.Generic.List<CarrinhoItemViewModel>() };
            model.Carrinho = carrinho;

            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            if (carrinho.Itens.Count > 0)
            {
                var request = new CheckoutRequest
                {
                    UserId = user.Id,
                    Total = carrinho.Total,
                    Endereco = model.Endereco,
                    Numero = model.Numero,
                    Cep = model.Cep,
                    Cidade = model.Cidade,
                    Estado = model.Estado,
                    MetodoPagamento = model.Metodo,
                    Itens = carrinho.Itens.Select(i => new CheckoutItemDto
                    {
                        ProdutoId = i.ProdutoId,
                        Nome = i.Nome,
                        Quantidade = i.Quantidade,
                        PrecoUnitario = i.PrecoUnitario
                    }).ToList()
                };

                var result = await _checkoutService.ProcessarCheckoutAsync(request);
                if (!result.Sucesso)
                {
                    TempData["Erro"] = result.MensagemErro;
                    return View(model);
                }
            }

            HttpContext.Session.SetObject("CART", new CarrinhoViewModel { Itens = new System.Collections.Generic.List<CarrinhoItemViewModel>() });
            return View("PedidoConfirmado");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async System.Threading.Tasks.Task<IActionResult> FinalizarCheckout()
        {
            var carrinho = HttpContext.Session.GetObject<CarrinhoViewModel>("CART")
                            ?? new CarrinhoViewModel { Itens = new System.Collections.Generic.List<CarrinhoItemViewModel>() };

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            if (carrinho.Itens.Count > 0)
            {
                var request = new CheckoutRequest
                {
                    UserId = user.Id,
                    Total = carrinho.Total,
                    Itens = carrinho.Itens.Select(i => new CheckoutItemDto
                    {
                        ProdutoId = i.ProdutoId,
                        Nome = i.Nome,
                        Quantidade = i.Quantidade,
                        PrecoUnitario = i.PrecoUnitario
                    }).ToList()
                };

                var result = await _checkoutService.ProcessarCheckoutAsync(request);
                if (!result.Sucesso)
                {
                    TempData["Erro"] = result.MensagemErro;
                    return RedirectToAction("Checkout");
                }
            }

            HttpContext.Session.SetObject("CART", new CarrinhoViewModel { Itens = new System.Collections.Generic.List<CarrinhoItemViewModel>() });
            return View("PedidoConfirmado");
        }

        [HttpGet]
        public IActionResult Registrar()
        {
            var theme = Request.Cookies["theme"];
            ViewData["Theme"] = string.IsNullOrWhiteSpace(theme) ? "dark" : theme;
            return View(new RegisterVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(RegisterVm model)
        {
            if (!ModelState.IsValid) return View(model);

            var nomeCompleto = string.IsNullOrWhiteSpace(model.Sobrenome)
                ? model.Nome
                : (model.Nome + " " + model.Sobrenome).Trim();

            var novo = new AlphaEssence.Infrastructure.Entities.AppUser
            {
                UserName = model.Email.Trim(), // Identity uses UserName
                Email = model.Email.Trim(),
                Nome = nomeCompleto
            };

            // Cria usuário com senha e hash automático
            var result = await _userManager.CreateAsync(novo, model.Password);

            if (result.Succeeded)
            {
                // Atribui role
                await _userManager.AddToRoleAsync(novo, "Usuario");
                
                // Loga automaticamente
                await _signInManager.SignInAsync(novo, isPersistent: false);
                return RedirectToAction(nameof(Index));
            }
            
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}
