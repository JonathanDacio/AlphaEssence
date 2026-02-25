using System;
using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Domain.Entities
{
    public class Cupom
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        public decimal Percentual { get; set; }

        public bool Ativo { get; set; }

        public DateTime? Inicio { get; set; }

        public DateTime? Fim { get; set; }
    }
}
