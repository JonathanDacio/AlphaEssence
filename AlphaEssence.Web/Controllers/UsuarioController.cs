using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AlphaEssence.Infrastructure.Entities;
using AlphaEssence.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Linq;
using AlphaEssence.Application.Dtos;
using System.Collections.Generic;

namespace AlphaEssence.Web.Controllers
{
    [Authorize]
    public class UsuarioController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IPedidoRepository _pedidoRepository;

        public UsuarioController(UserManager<AppUser> userManager, IPedidoRepository pedidoRepository)
        {
            _userManager = userManager;
            _pedidoRepository = pedidoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(AppUser model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            user.Nome = model.Nome;
            user.Email = model.Email;
            user.Cep = model.Cep;
            user.Endereco = model.Endereco;
            user.Cidade = model.Cidade;
            user.Estado = model.Estado;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Ok"] = "Perfil atualizado com sucesso!";
                return RedirectToAction(nameof(Perfil));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Historico()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Home");

            var pedidos = await _pedidoRepository.ListarPorUsuarioAsync(user.Id);
            
            // Map to the structure expected by the View (Historico.cshtml)
            // The view uses @model IReadOnlyList<AlphaEssence.Application.Dtos.OrderRecord>
            // and expects items to have Subtotal
            var model = pedidos.Select(p => new OrderRecord
            {
                Id = p.Id,
                Timestamp = p.DataPedido,
                Total = p.Total,
                Items = p.Itens.Select(it => new OrderItem
                {
                    Nome = it.NomeProduto,
                    Quantidade = it.Quantidade,
                    PrecoUnitario = it.PrecoUnitario
                    // Subtotal is read-only in OrderItem
                }).ToList()
            }).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Perfil));
        }
    }
}
