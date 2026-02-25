using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Infrastructure.Persistence;

namespace AlphaEssence.Web.Controllers
{
    public class ProdutoImagemController : Controller
    {
        private readonly AlphaEssenceContext _context;

        public ProdutoImagemController(AlphaEssenceContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ResponseCache(Duration = 3600)]
        public async Task<IActionResult> GetImagem(int id)
        {
            var imagem = await _context.ProdutoImagens
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (imagem == null || imagem.Dados == null || imagem.Dados.Length == 0)
            {
                // Retorna um placeholder ou 404
                // return Redirect("~/img/placeholder.png");
                return NotFound();
            }

            return File(imagem.Dados, imagem.ContentType ?? "image/jpeg");
        }
    }
}
