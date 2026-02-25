using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Web.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Web.Extensions;
using AlphaEssence.Web.Services;

namespace AlphaEssence.Web.Controllers;

/// <summary>
/// Fluxo de carrinho e checkout (protótipo).
/// </summary>
public class CarrinhoController : Controller
{
    private readonly IProdutoService _produtoService;
    private readonly IPromotionsService _promotionsService;
    private const string CartKey = "CART";

    public CarrinhoController(IProdutoService produtoService, IPromotionsService promotionsService)
    {
        _produtoService = produtoService;
        _promotionsService = promotionsService;
    }

    private CarrinhoViewModel GetCarrinho()
    {
        var carrinho = HttpContext.Session.GetObject<CarrinhoViewModel>(CartKey);
        return carrinho ?? new CarrinhoViewModel { Itens = new List<CarrinhoItemViewModel>() };
    }

    private void SaveCarrinho(CarrinhoViewModel carrinho)
    {
        HttpContext.Session.SetObject(CartKey, carrinho);
    }

    /// <summary>
    /// Exibe o estado atual do carrinho.
    /// </summary>
    /// <returns>View com itens, subtotal, descontos e total.</returns>
    [HttpGet]
    public IActionResult Index()
    {
        var vm = GetCarrinho();
        return View(vm);
    }

    /// <summary>
    /// Adiciona um produto ao carrinho.
    /// </summary>
    /// <param name="produtoId">Identificador do produto.</param>
    /// <param name="quantidade">Quantidade desejada.</param>
    /// <returns>Redireciona para a página do carrinho.</returns>
    [HttpPost]
    public async Task<IActionResult> Adicionar(int produtoId, int quantidade)
    {
        if (quantidade < 1) quantidade = 1;

        var carrinho = GetCarrinho();

        // Verifica se o item já existe no carrinho
        var existente = carrinho.Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (existente != null)
        {
            existente.Quantidade += quantidade;
        }
        else
        {
            // Busca informações do produto para incluir no carrinho
            var produto = await _produtoService.ObterProdutoPorIdAsync(produtoId);

            if (produto == null)
            {
                TempData["ErroCarrinho"] = "Produto não encontrado.";
                return RedirectToAction(nameof(Index));
            }

            carrinho.Itens.Add(new CarrinhoItemViewModel
            {
                ProdutoId = produto.Id,
                Nome = produto.Nome,
                ImagemUrl = produto.ImagemUrl,
                PrecoUnitario = produto.PrecoPix,
                Quantidade = quantidade
            });
        }

        SaveCarrinho(carrinho);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Adiciona um produto ao carrinho e retorna estado em JSON (para mini cart lateral).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AdicionarAjax(int produtoId, int quantidade)
    {
        if (quantidade < 1) quantidade = 1;

        var carrinho = GetCarrinho();

        var existente = carrinho.Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (existente != null)
        {
            existente.Quantidade += quantidade;
        }
        else
        {
            var produto = await _produtoService.ObterProdutoPorIdAsync(produtoId);
            if (produto == null)
                return Json(new { ok = false, message = "Produto não encontrado." });
            carrinho.Itens.Add(new CarrinhoItemViewModel
            {
                ProdutoId = produto.Id,
                Nome = produto.Nome,
                ImagemUrl = produto.ImagemUrl,
                PrecoUnitario = produto.PrecoPix,
                Quantidade = quantidade
            });
        }

        SaveCarrinho(carrinho);

        var items = carrinho.Itens.Select(i => new {
            id = i.ProdutoId,
            nome = i.Nome,
            imagemUrl = i.ImagemUrl,
            preco = i.PrecoUnitario.ToString("F2"),
            quantidade = i.Quantidade,
            subtotalItem = i.Subtotal.ToString("F2")
        }).ToList();
        var subtotal = carrinho.Subtotal.ToString("F2");
        var frete = carrinho.Frete.ToString("F2");
        var desconto = carrinho.Desconto.ToString("F2");
        var total = carrinho.Total.ToString("F2");
        var itemCount = carrinho.Itens.Sum(i => i.Quantidade);
        return Json(new { ok = true, items, subtotal, frete, desconto, total, itemCount });
    }

    /// <summary>
    /// Atualiza a quantidade de um item no carrinho.
    /// </summary>
    /// <param name="produtoId">Identificador do produto.</param>
    /// <param name="novaQuantidade">Nova quantidade (mínimo 1).</param>
    /// <returns>JSON com subtotais e total atualizados.</returns>
    [HttpPost]
    public IActionResult AtualizarQuantidade(int produtoId, int novaQuantidade)
    {
        var carrinho = GetCarrinho();
        var item = carrinho.Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (item != null)
        {
            item.Quantidade = Math.Max(1, novaQuantidade);
        }

        SaveCarrinho(carrinho);
        var subtotalItem = (item?.Subtotal ?? 0m).ToString("F2");
        var subtotal = carrinho.Subtotal.ToString("F2");
        var total = carrinho.Total.ToString("F2");
        var itemCount = carrinho.Itens.Sum(i => i.Quantidade);
        return Json(new { subtotalItem, subtotal, total, itemCount });
    }

    /// <summary>
    /// Remove um item do carrinho.
    /// </summary>
    /// <param name="produtoId">Identificador do produto.</param>
    /// <returns>JSON com subtotal e total após remoção.</returns>
    [HttpPost]
    public IActionResult Remover(int produtoId)
    {
        var carrinho = GetCarrinho();
        carrinho.Itens = carrinho.Itens.Where(i => i.ProdutoId != produtoId).ToList();
        SaveCarrinho(carrinho);
        var subtotal = carrinho.Subtotal.ToString("F2");
        var total = carrinho.Total.ToString("F2");
        var itemCount = carrinho.Itens.Sum(i => i.Quantidade);
        return Json(new { subtotal, total, itemCount });
    }

    

    /// <summary>
    /// Aplica um cupom de desconto ao carrinho, se válido.
    /// </summary>
    /// <param name="cupom">Código do cupom.</param>
    /// <returns>JSON com desconto e total atualizados.</returns>
    [HttpPost]
    public async Task<IActionResult> AplicarCupom(string cupom)
    {
        var carrinho = GetCarrinho();
        var c = await _promotionsService.GetCouponAsync(cupom ?? string.Empty);
        bool success = false;
        string message = "Cupom inválido ou expirado.";

        if (c != null)
        {
            var pct = Math.Clamp(c.Percentual, 0m, 100m) / 100m;
            carrinho.Desconto = Math.Round(carrinho.Subtotal * pct, 2);
            success = true;
            message = "Cupom aplicado com sucesso!";
        }
        else
        {
            carrinho.Desconto = 0m;
        }
        SaveCarrinho(carrinho);
        var desconto = carrinho.Desconto.ToString("F2");
        var total = carrinho.Total.ToString("F2");
        return Json(new { success, message, desconto, total });
    }

    /// <summary>
    /// Calcula o valor de frete com regra simplificada.
    /// </summary>
    /// <param name="cep">CEP informado pelo usuário.</param>
    /// <returns>JSON com frete e total atualizados.</returns>
    [HttpPost]
    public IActionResult CalcularEntrega(string cep)
    {
        var carrinho = GetCarrinho();
        // Regra simples de frete fake: grátis para CEPs iniciando com 01, caso contrário 19,90
        if (!string.IsNullOrWhiteSpace(cep) && cep.Trim().StartsWith("01"))
        {
            carrinho.Frete = 0m;
        }
        else
        {
            carrinho.Frete = 19.90m;
        }
        
        // Persist CEP for Checkout usage
        if (!string.IsNullOrWhiteSpace(cep))
        {
            HttpContext.Session.SetString("UserCep", cep);
        }

        SaveCarrinho(carrinho);
        var frete = carrinho.Frete.ToString("F2");
        var total = carrinho.Total.ToString("F2");
        return Json(new { frete, total });
    }
}
