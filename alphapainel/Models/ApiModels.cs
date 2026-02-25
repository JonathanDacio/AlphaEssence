using System;
using System.Collections.Generic;

namespace alphapainel.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal Custo { get; set; }
        public int Estoque { get; set; }
        public string ImagemUrl { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public List<string> Beneficios { get; set; } = new List<string>();
    }

    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime DateBirth { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class CategoryStatDto
    {
        public string Categoria { get; set; } = string.Empty;
        public int Qty { get; set; }
    }

    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Imagem { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }

    public class SaleStatDto
    {
        public string Label { get; set; } = string.Empty;
        public decimal Vendas { get; set; }
        public decimal Custo { get; set; }
        public int Period { get; set; }
    }
}
