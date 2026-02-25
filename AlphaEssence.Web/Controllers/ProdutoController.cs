using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using AlphaEssence.Domain.Entities;
using System;

namespace AlphaEssence.Web.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService, IWebHostEnvironment env)
        {
            _produtoService = produtoService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> Detalhes(int id)
        {
            var produto = await _produtoService.ObterProdutoPorIdAsync(id);
            if (produto == null) return NotFound();

            // Resolve images
            AlphaEssence.Web.Helpers.ProdutoFileSystemHelper.ResolverImagemPrincipal(produto, _env);
            ProcessarSaboresDinamicos(produto);

            // Metadados
            string categoria = (!string.IsNullOrWhiteSpace(produto.Categoria) ? produto.Categoria : ExtrairCategoria(produto.ImagemUrl)) ?? "Produto";
            string tamanho = ExtrairTamanho(produto.Nome) ?? ExtrairTamanho(produto.ImagemUrl) ?? "N/A";
            string apresentacao = ExtrairApresentacao(produto.Nome) ?? ExtrairApresentacao(produto.ImagemUrl) ?? "—";

            ViewBag.Specs = new List<KeyValuePair<string, string>>
            {
                new("Categoria", categoria),
                new("Tamanho/Peso", tamanho),
                new("Apresentação", apresentacao)
            };

            // Produtos relacionados
            var todos = await _produtoService.ObterTodosProdutosAsync();
            var relacionados = todos
                .Where(p => p.Id != produto.Id &&
                    string.Equals((p.Categoria ?? ExtrairCategoria(p.ImagemUrl) ?? string.Empty), categoria, StringComparison.OrdinalIgnoreCase))
                .Take(4)
                .ToList();

            foreach(var r in relacionados) 
            {
                AlphaEssence.Web.Helpers.ProdutoFileSystemHelper.ResolverImagemPrincipal(r, _env);
            }

            ViewBag.Relacionados = relacionados;

            return View(produto);
        }

        [HttpGet]
        public async Task<IActionResult> Categoria(string categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria)) return RedirectToAction("Index", "Home");

            var todos = await _produtoService.ObterTodosProdutosAsync();
            foreach(var p in todos) 
            {
                AlphaEssence.Web.Helpers.ProdutoFileSystemHelper.ResolverImagemPrincipal(p, _env);
            }

            var filtrados = todos
                .Where(p => string.Equals(p.Categoria ?? ExtrairCategoria(p.ImagemUrl) ?? string.Empty, categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ViewBag.CategoriaNome = categoria;
            return View("Categoria", filtrados);
        }

        private void ProcessarSaboresDinamicos(Produto produto)
        {
             // === Lógica de Sabores Dinâmicos (FileSystem) ===
             string? targetPath = null;
            string relPath = "";

            if (!string.IsNullOrWhiteSpace(produto.ImagemUrl) && !string.IsNullOrWhiteSpace(_env.WebRootPath))
            {
                var r = produto.ImagemUrl.TrimStart('/', '\\');
                var f = System.IO.Path.Combine(_env.WebRootPath, r);
                if (System.IO.Directory.Exists(f))
                {
                    targetPath = f;
                    relPath = r;
                }
            }

            // Fallback: Busca Inteligente (Fuzzy Search)
            if (string.IsNullOrEmpty(targetPath) && !string.IsNullOrWhiteSpace(produto.Nome))
            {
                try
                {
                    var imgRoot = System.IO.Path.Combine(_env.WebRootPath, "img");
                    if(System.IO.Directory.Exists(imgRoot)) {
                        var catDirs = System.IO.Directory.GetDirectories(imgRoot);
                        foreach (var catDir in catDirs)
                        {
                            var prodDirs = System.IO.Directory.GetDirectories(catDir);
                            foreach (var prodDir in prodDirs)
                            {
                                var dirName = System.IO.Path.GetFileName(prodDir);
                                if (AlphaEssence.Web.Helpers.ProdutoFileSystemHelper.SaoNomesSimilares(dirName, produto.Nome))
                                {
                                    targetPath = prodDir;
                                    relPath = System.IO.Path.GetRelativePath(_env.WebRootPath, targetPath).Replace("\\", "/");
                                    produto.ImagemUrl = "/" + relPath;
                                    goto Found;
                                }
                            }
                        }
                    }
                }
                catch { /* Ignore */ }
            }

            Found:
            if (!string.IsNullOrEmpty(targetPath) && System.IO.Directory.Exists(targetPath))
            {
                try 
                {
                    var subDirs = System.IO.Directory.GetDirectories(targetPath);
                    if (subDirs.Any())
                    {
                        produto.Variacoes ??= new List<ProdutoVariacao>();
                        
                        foreach (var dir in subDirs)
                        {
                            var dirInfo = new System.IO.DirectoryInfo(dir);
                            var files = dirInfo.GetFiles("*.*")
                                .Where(f => f.Extension.ToLower() == ".jpg" || f.Extension.ToLower() == ".png" || f.Extension.ToLower() == ".jpeg" || f.Extension.ToLower() == ".webp")
                                .OrderBy(f => f.Name)
                                .ToList();

                            if (files.Any())
                            {
                                var flavorName = dirInfo.Name;
                                var images = files.Select(f => $"/{relPath}/{flavorName}/{f.Name}".Replace("\\", "/")).ToList();
                                var existingVar = produto.Variacoes.FirstOrDefault(v => string.Equals(v.Nome, flavorName, StringComparison.OrdinalIgnoreCase));
                                if (existingVar != null) existingVar.Imagens = images;
                                else produto.Variacoes.Add(new ProdutoVariacao { Nome = flavorName, Imagens = images });
                            }
                        }
                        produto.Variacoes = produto.Variacoes
                            .GroupBy(v => v.Nome.ToLower())
                            .Select(g => g.First())
                            .OrderBy(v => v.Nome)
                            .ToList();
                    }
                }
                catch { /* Ignore */ }
            }
        }

        private static string? ExtrairCategoria(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho)) return null;
            // Handle both /img/ and img/ at start
            var path = caminho.Replace("\\", "/");
            var imgToken = "/img/";
            var idx = path.IndexOf(imgToken, StringComparison.OrdinalIgnoreCase);
            
            if (idx < 0 && path.StartsWith("img/", StringComparison.OrdinalIgnoreCase))
            {
                imgToken = "img/";
                idx = 0;
            }

            if (idx < 0) return null;
            
            var start = idx + imgToken.Length;
            var rest = path.Substring(start);
            var slash = rest.IndexOf('/');
            if (slash < 0) return null;
            
            var categoria = rest.Substring(0, slash).Trim();
            return string.IsNullOrWhiteSpace(categoria) ? null : categoria;
        }

        private static string? ExtrairTamanho(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            var padroes = new[]
            {
                new Regex(@"(\d{2,4})\s*(g|G)\b"),
                new Regex(@"(\d{2,4})\s*(ml|ML|mL)\b"),
                new Regex(@"(\d{2,4})\s*(caps|Caps|CAPS|cápsulas|Cápsulas)\b")
            };
            foreach (var rx in padroes)
            {
                var m = rx.Match(texto);
                if (m.Success) return m.Groups[1].Value + " " + m.Groups[2].Value.ToLower();
            }
            return null;
        }

        private static string? ExtrairApresentacao(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            var termos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"pote", "Pote"}, {"refil", "Refil"}, {"sachê", "Sachê"}, {"sache", "Sachê"},
                {"barra", "Barra"}, {"cáps", "Cápsulas"}, {"caps", "Cápsulas"}
            };
            foreach (var kv in termos)
            {
                if (texto.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0) return kv.Value;
            }
            return null;
        }
    }
}
