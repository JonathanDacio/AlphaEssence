using System;
using System.Collections.Generic;

namespace AlphaEssence.Web.Models
{
    public class CouponVm
    {
        public string Codigo { get; set; } = string.Empty;
        public decimal Percentual { get; set; } // 0 a 100
        public bool Ativo { get; set; }
        public DateTime? Inicio { get; set; }
        public DateTime? Fim { get; set; }
    }

    public class HomeBannerSettings
    {
        public bool Enabled { get; set; }
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
        public string? LinkUrl { get; set; }
    }
}
