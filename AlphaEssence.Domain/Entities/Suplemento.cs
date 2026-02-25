namespace AlphaEssence.Domain.Entities
{
    /// <summary>Modelo persistido de suplementos; relaciona Categoria e Marca.</summary>
    public class Suplemento
    {
        /// <summary>Chave primária no banco/domínio.</summary>
        public int Id { get; set; }

        /// <summary>Nome do suplemento conforme cadastro administrativo.</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Descrição técnica para exibição detalhada.</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Preço corrente utilizado em operações de venda/relatórios.</summary>
        public decimal Preco { get; set; }

        /// <summary>Custo do produto para cálculo de lucro.</summary>
        public decimal Custo { get; set; }

        public int Estoque { get; set; }

        /// <summary>Peso/embalagem (ex.: "1kg").</summary>
        public string Peso { get; set; } = string.Empty;

        /// <summary>Sabor cadastrado (ex.: "Chocolate").</summary>
        public string Sabor { get; set; } = string.Empty;

        /// <summary>Lista de benefícios separados por vírgula ou JSON.</summary>
        public string Beneficios { get; set; } = string.Empty;

        /// <summary>Caminho/URL da imagem principal utilizada no catálogo.</summary>
        public string ImagemPrincipal { get; set; } = string.Empty;

        /// <summary>Chave estrangeira para <see cref="Categoria"/>.</summary>
        public int CategoriaId { get; set; }

        /// <summary>Navegação para a categoria do suplemento.</summary>
        public Categoria? Categoria { get; set; }

        /// <summary>Chave estrangeira para <see cref="Marca"/>.</summary>
        public int MarcaId { get; set; }

        /// <summary>Navegação para a marca do suplemento.</summary>
        public Marca? Marca { get; set; }

        public ICollection<ProdutoImagem> Imagens { get; set; } = new List<ProdutoImagem>();
    }
}
