using System.Collections.Generic;
using System.Linq;

namespace AlphaEssence.Web.Models;

public class CarrinhoItemViewModel
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string ImagemUrl { get; set; } = string.Empty;
    public decimal PrecoUnitario { get; set; }
    public int Quantidade { get; set; }
    public decimal Subtotal => PrecoUnitario * Quantidade;
}

public class CarrinhoViewModel
{
    public List<CarrinhoItemViewModel> Itens { get; set; } = new();
    public decimal Frete { get; set; }
    public decimal Desconto { get; set; }
    public decimal Subtotal => Itens.Sum(i => i.Subtotal);
    public decimal Total => Subtotal + Frete - Desconto;
}
