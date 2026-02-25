using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Web.Models;


namespace AlphaEssence.Web.Services
{
    public class DbPromotionsService : IPromotionsService
    {
        private readonly AlphaEssenceContext _context;

        // Mantendo Banner em memória por enquanto (conforme estratégia definida)
        private static HomeBannerSettings Banner = new()
        {
            Enabled = false,
            Title = "Promoções de Fim de Semana",
            ImageUrl = "/img/banners/weekend.png",
            LinkUrl = "/Home/Catalogo"
        };

        public DbPromotionsService(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CouponVm>> GetCouponsAsync()
        {
            var list = await _context.Cupons.AsNoTracking().ToListAsync();
            return list.Select(c => new CouponVm
            {
                Codigo = c.Codigo,
                Percentual = c.Percentual,
                Ativo = c.Ativo,
                Inicio = c.Inicio,
                Fim = c.Fim
            });
        }

        public async Task<CouponVm?> GetCouponAsync(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return null;
            var normalized = codigo.Trim().ToUpperInvariant();
            var c = await _context.Cupons.AsNoTracking().FirstOrDefaultAsync(x => x.Codigo == normalized);

            if (c == null) return null;

            // Validação de validade (igual ao FakePromotionsService)
            var now = DateTime.UtcNow;
            if (!c.Ativo) return null;
            if (c.Inicio.HasValue && c.Inicio.Value.Date > now.Date) return null;
            if (c.Fim.HasValue && c.Fim.Value.Date < now.Date) return null;

            return new CouponVm
            {
                Codigo = c.Codigo,
                Percentual = c.Percentual,
                Ativo = c.Ativo,
                Inicio = c.Inicio,
                Fim = c.Fim
            };
        }

        public async Task<bool> AddOrUpdateCouponAsync(CouponVm model)
        {
            if (string.IsNullOrWhiteSpace(model.Codigo)) return false;

            var existing = await _context.Cupons.FirstOrDefaultAsync(c => c.Codigo == model.Codigo);
            if (existing == null)
            {
                _context.Cupons.Add(new Cupom
                {
                    Codigo = model.Codigo.Trim().ToUpperInvariant(),
                    Percentual = Math.Clamp(model.Percentual, 0m, 100m),
                    Ativo = model.Ativo,
                    Inicio = model.Inicio,
                    Fim = model.Fim
                });
            }
            else
            {
                existing.Percentual = Math.Clamp(model.Percentual, 0m, 100m);
                existing.Ativo = model.Ativo;
                existing.Inicio = model.Inicio;
                existing.Fim = model.Fim;
                _context.Cupons.Update(existing);
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteCouponAsync(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return false;
            var existing = await _context.Cupons.FirstOrDefaultAsync(c => c.Codigo == codigo);
            
            if (existing == null) return false;

            _context.Cupons.Remove(existing);
            return await _context.SaveChangesAsync() > 0;
        }

        public Task<HomeBannerSettings> GetHomeBannerAsync()
        {
            return Task.FromResult(Banner);
        }

        public Task<bool> SaveHomeBannerAsync(HomeBannerSettings settings)
        {
            Banner.Enabled = settings.Enabled;
            Banner.Title = settings.Title;
            Banner.ImageUrl = settings.ImageUrl;
            Banner.LinkUrl = settings.LinkUrl;
            return Task.FromResult(true);
        }
    }
}
