namespace AlphaEssence.Web.Models;

public class PagamentoViewModel
{
    public string Endereco { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Metodo { get; set; } = "Pix";
    public CarrinhoViewModel Carrinho { get; set; } = new();
}
