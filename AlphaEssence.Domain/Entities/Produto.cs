namespace AlphaEssence.Domain.Entities
{
    /// <summary>Modelo de exibição no catálogo (UI).</summary>
    public class Produto
    {
        /// <summary>Identificador do produto no contexto de exibição.</summary>
        public int Id { get; set; }

        /// <summary>Nome comercial exibido nos cards e páginas.</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>URL da imagem principal usada na vitrine/listagem.</summary>
        public string ImagemUrl { get; set; } = string.Empty;

        /// <summary>Texto descritivo opcional, utilizado em detalhes.</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Preço base/original para comparação visual.</summary>
        public decimal Preco { get; set; }

        /// <summary>Texto informativo de parcelamento (ex.: "Até 4x de R$ 37,47").</summary>
        public string TextoParcelas { get; set; } = string.Empty;

        /// <summary>Preço para pagamento instantâneo (ex.: PIX), destacado em UI.</summary>
        public decimal PrecoPix { get; set; }

        /// <summary>Custo do produto para cálculo de lucro.</summary>
        public decimal Custo { get; set; }

        /// <summary>Quantidade em estoque.</summary>
        public int Estoque { get; set; }

        /// <summary>Avaliação média do produto (ex.: 5 estrelas), para UX.</summary>
        public int Avaliacao { get; set; }



        /// <summary>Categoria de catálogo (ex.: "CREATINA", "WHEY PROTEIN").</summary>
        public string Categoria { get; set; } = string.Empty;

        /// <summary>Lista de benefícios exibidos na página de detalhes.</summary>
        public List<string> Beneficios { get; set; } = new();

        /// <summary>Conjunto de variações (ex.: sabores) com imagens para a galeria.</summary>
        public List<ProdutoVariacao> Variacoes { get; set; } = new();

        public List<ProdutoImagem> ImagensDb { get; set; } = new();
    }
}
