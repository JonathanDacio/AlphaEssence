namespace AlphaEssence.Domain.Entities
{
    /// <summary>Variação de produto para apresentação; inclui imagens de galeria.</summary>
    public class ProdutoVariacao
    {
        /// <summary>Nome da variação (ex.: "Abacaxi com Coco").</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Imagens da galeria dessa variação (primeira é a principal).</summary>
        public List<string> Imagens { get; set; } = new();
    }
}