using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Application.Interfaces;

namespace AlphaEssence.Infrastructure.Repositories
{
    /// <summary>Repositório de produtos conectado ao EF Core.</summary>
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AlphaEssenceContext _context;
        public ProdutoRepository(AlphaEssenceContext context)
        {
            _context = context;
        }

        private static Produto Map(Suplemento s)
        {
            // Mapeia entidade Suplemento (persistência) para Produto (UI)
            var p = new Produto
            {
                Id = s.Id,
                Nome = s.Nome,
                Descricao = s.Descricao ?? string.Empty,
                Preco = s.Preco,
                Custo = s.Custo,
                Estoque = s.Estoque, // Map Estoque
                PrecoPix = s.Preco * 0.95m, // Regra simples 5% desconto
                ImagemUrl = s.ImagemPrincipal,
                Categoria = s.Categoria?.Nome ?? "Geral",
                TextoParcelas = $"Até 3x de R$ {(s.Preco / 3):N2}",
                Avaliacao = 5,

                Beneficios = !string.IsNullOrWhiteSpace(s.Beneficios)
                    ? s.Beneficios.Split(new[] { ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries).Select(b => b.Trim()).ToList()
                    : new List<string> { s.Sabor, s.Peso },
                Variacoes = new List<ProdutoVariacao>
                {
                    // Cria uma variação 'padrão' baseada no próprio suplemento
                    new ProdutoVariacao 
                    { 
                        Nome = s.Sabor, 
                        Imagens = new List<string> { s.ImagemPrincipal } 
                    }
                },
                ImagensDb = s.Imagens.ToList() // Map Imagens
            };
            
            // Força a URL da ImagemDb a estar na ImagemUrl caso exista no banco
            if (p.ImagensDb != null && p.ImagensDb.Any())
            {
                p.ImagemUrl = $"/ProdutoImagem/GetImagem/{p.ImagensDb.First().Id}";
            }
            return p;
        }

        public async Task<IEnumerable<Produto>> ListarAsync()
        {
            var sups = await _context.Suplementos
                .Include(x => x.Categoria)
                .Include(x => x.Marca)
                .Include(x => x.Imagens) // Include Imagens
                .ToListAsync();
            return sups.Select(Map);
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            var sup = await _context.Suplementos
                .Include(x => x.Categoria)
                .Include(x => x.Marca)
                .Include(x => x.Imagens) // Include Imagens
                .FirstOrDefaultAsync(x => x.Id == id);
            return sup == null ? null : Map(sup);
        }

        public async Task<Produto> CriarAsync(Produto novo)
        {
            // Busca ou Cria Categoria
            var catNome = string.IsNullOrWhiteSpace(novo.Categoria) ? "Geral" : novo.Categoria.Trim();
            var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Nome == catNome);
            if (categoria == null)
            {
                categoria = new Categoria { Nome = catNome, Descricao = "Gerada Automaticamente" };
                _context.Categorias.Add(categoria);
                await _context.SaveChangesAsync();
            }

            // Busca ou Cria Marca
            var marcaNome = "AlphaEssence"; // Default
            var marca = await _context.Marcas.FirstOrDefaultAsync(m => m.Nome == marcaNome);
            if (marca == null)
            {
                marca = new Marca { Nome = marcaNome };
                _context.Marcas.Add(marca);
                await _context.SaveChangesAsync();
            }

            // Mapeamento UI -> Persistencia
            var sup = new Suplemento
            {
                Nome = novo.Nome,
                Descricao = novo.Descricao,
                Preco = novo.Preco,
                Custo = novo.Custo,
                Estoque = novo.Estoque, // Map Estoque
                ImagemPrincipal = novo.ImagemUrl,
                CategoriaId = categoria.Id,
                MarcaId = marca.Id,
                Peso = "N/A",
                Sabor = "Padrão",
                Beneficios = novo.Beneficios != null ? string.Join(", ", novo.Beneficios) : string.Empty
            };

            // Tenta extrair sabor da variação se houver
            if (novo.Variacoes.Any())
            {
                sup.Sabor = novo.Variacoes.First().Nome;
                if (novo.Variacoes.First().Imagens.Any())
                    sup.ImagemPrincipal = novo.Variacoes.First().Imagens.First();
            }

            // Converter ImagemUrl base64 string em ProdutoImagem
            if (!string.IsNullOrWhiteSpace(novo.ImagemUrl) && novo.ImagemUrl.StartsWith("data:image"))
            {
                try
                {
                    var split = novo.ImagemUrl.Split(new[] { ';', ',' }, 3);
                    if (split.Length == 3)
                    {
                        var img = new ProdutoImagem
                        {
                            ContentType = split[0].Replace("data:", ""),
                            Dados = Convert.FromBase64String(split[2])
                        };
                        sup.Imagens.Add(img);
                        sup.ImagemPrincipal = "";
                    }
                }
                catch { /* ignore */ }
            }
            else if (!string.IsNullOrEmpty(novo.ImagemUrl) && !novo.ImagemUrl.StartsWith("/ProdutoImagem/GetImagem"))
            {
                sup.ImagemPrincipal = novo.ImagemUrl;
            }

            if (novo.ImagensDb != null && novo.ImagensDb.Any())
            {
               foreach(var img in novo.ImagensDb)
               {
                   sup.Imagens.Add(new ProdutoImagem 
                   { 
                       Dados = img.Dados, 
                       ContentType = img.ContentType 
                   });
               }
            }

            _context.Suplementos.Add(sup);
            await _context.SaveChangesAsync();

            novo.Id = sup.Id;
            return novo;
        }

        public async Task<bool> AtualizarAsync(Produto produto)
        {
            var existing = await _context.Suplementos
                .Include(s => s.Imagens)
                .FirstOrDefaultAsync(s => s.Id == produto.Id);
            if (existing == null) return false;

            existing.Nome = produto.Nome;
            existing.Descricao = produto.Descricao;
            existing.Preco = produto.Preco;
            existing.Custo = produto.Custo;
            existing.Estoque = produto.Estoque; // Map Estoque
            existing.Beneficios = produto.Beneficios != null ? string.Join(", ", produto.Beneficios) : string.Empty;

            // Converter ImagemUrl data:image para ProdutoImagem e limpar anteriores
            if (!string.IsNullOrWhiteSpace(produto.ImagemUrl) && produto.ImagemUrl.StartsWith("data:image"))
            {
                try 
                {
                    var split = produto.ImagemUrl.Split(new[] { ';', ',' }, 3);
                    if (split.Length == 3)
                    {
                        existing.Imagens.Clear();
                        var img = new ProdutoImagem
                        {
                            ContentType = split[0].Replace("data:", ""),
                            Dados = Convert.FromBase64String(split[2])
                        };
                        existing.Imagens.Add(img);
                        existing.ImagemPrincipal = ""; // clears string
                    }
                }
                catch { /* Ignora se for lixo */ }
            }
            else if (!produto.ImagemUrl.StartsWith("/ProdutoImagem/GetImagem"))
            {
                existing.ImagemPrincipal = produto.ImagemUrl;
            }

            // Update Categoria
            if (!string.IsNullOrWhiteSpace(produto.Categoria))
            {
                 var catNome = produto.Categoria.Trim();
                 var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Nome == catNome);
                 if (categoria == null)
                 {
                    categoria = new Categoria { Nome = catNome, Descricao = "Gerada Automaticamente" };
                    _context.Categorias.Add(categoria);
                    await _context.SaveChangesAsync();
                 }
                 existing.CategoriaId = categoria.Id;
            }
            
            // Se houver variação, atualiza sabor/imagem
            if (produto.Variacoes.Any())
            {
                existing.Sabor = produto.Variacoes.First().Nome;
                if (produto.Variacoes.First().Imagens.Any())
                   existing.ImagemPrincipal = produto.Variacoes.First().Imagens.First();
            }

            _context.Suplementos.Update(existing);
            // Update images logic: Add new images
            if (produto.ImagensDb != null && produto.ImagensDb.Any())
            {
                foreach (var item in produto.ImagensDb)
                {
                    // Only add if it's new (Id=0)
                    if (item.Id == 0)
                    {
                        existing.Imagens.Add(new ProdutoImagem 
                        {
                            Dados = item.Dados,
                            ContentType = item.ContentType
                        });
                    }
                }
            }

            _context.Suplementos.Update(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var existing = await _context.Suplementos.FindAsync(id);
            if (existing == null) return false;
            
            _context.Suplementos.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoverImagemAsync(int id)
        {
            var img = await _context.ProdutoImagens.FindAsync(id);
            if (img == null) return false;
            
            _context.ProdutoImagens.Remove(img);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}