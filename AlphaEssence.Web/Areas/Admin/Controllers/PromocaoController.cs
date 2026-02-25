using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AlphaEssence.Web.Services;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Web.Models;
using System.Threading.Tasks;
using System;
using System.Globalization;


namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarPromocao")]
    [Route("painel/promocoes")]
    [Area("Admin")]
public class PromocaoController : Controller
    {
        private readonly IPromotionsService _promotionsService;
        private readonly IPermissionService _permissionService; // Assuming legacy permission check is still desired

        public PromocaoController(IPromotionsService promotionsService, IPermissionService permissionService)
        {
            _promotionsService = promotionsService;
            _permissionService = permissionService;
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> Index()
        {
            // Migrated from Cupons
            var list = await _promotionsService.GetCouponsAsync();
            return View(list);
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarPromocao")]
        [Route("adicionar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarCupom(string Codigo, string Percentual, bool Ativo, DateTime? Inicio, DateTime? Fim)
        {
            // Logic from GerenteController (more complete)
            var codigo = (Codigo ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                TempData["Erro"] = "Informe o cÃ³digo do cupom.";
                return RedirectToAction(nameof(Index));
            }

            var rawPct = (Percentual ?? string.Empty).Trim();
            decimal pct;
            if (!decimal.TryParse(rawPct, NumberStyles.Number, CultureInfo.CurrentCulture, out pct) &&
                !decimal.TryParse(rawPct.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out pct))
            {
                TempData["Erro"] = "Percentual invÃ¡lido.";
                return RedirectToAction(nameof(Index));
            }
            pct = Math.Clamp(pct, 0m, 100m);

            if (Inicio.HasValue && Inicio.Value.Date < DateTime.Today)
            {
                TempData["Erro"] = "A data de inÃ­cio nÃ£o pode ser anterior a hoje.";
                return RedirectToAction(nameof(Index));
            }

            if (Fim.HasValue && Fim.Value.Date < DateTime.Today)
            {
                TempData["Erro"] = "A data de tÃ©rmino nÃ£o pode ser anterior a hoje.";
                return RedirectToAction(nameof(Index));
            }

            if (Inicio.HasValue && Fim.HasValue && Fim.Value < Inicio.Value)
            {
                TempData["Erro"] = "A data de tÃ©rmino deve ser posterior Ã  data de inÃ­cio.";
                return RedirectToAction(nameof(Index));
            }

            var ok = await _promotionsService.AddOrUpdateCouponAsync(new CouponVm
            {
                Codigo = codigo,
                Percentual = pct,
                Ativo = Ativo, // logic corrected from request form check
                Inicio = Inicio,
                Fim = Fim
            });
            TempData[ok ? "Ok" : "Erro"] = ok ? "Cupom salvo." : "Falha ao salvar cupom.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Policy = "PodeExcluirPromocao")]
        [Route("remover")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverCupom(string codigo)
        {
            var ok = await _promotionsService.DeleteCouponAsync(codigo);
            TempData[ok ? "Ok" : "Erro"] = ok ? "Cupom removido." : "Cupom nÃ£o encontrado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Policy = "PodeVisualizarBanner")]
        [Route("banners")]
        public async Task<IActionResult> Banners()
        {
            var settings = await _promotionsService.GetHomeBannerAsync();
            return View(settings);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarBanner")]
        [Route("banners")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarBanner(HomeBannerSettings model)
        {
            var ok = await _promotionsService.SaveHomeBannerAsync(model);
            TempData[ok ? "Ok" : "Erro"] = ok ? "Banner salvo." : "Falha ao salvar banner.";
            return RedirectToAction(nameof(Banners));
        }
    }
}
