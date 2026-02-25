using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Web.Areas.Admin.Controllers;

[Authorize(Policy = "PodeVisualizarCategoria")]
[Area("Admin")]
public class CategoriaController : Controller
{
    private readonly AlphaEssenceContext _context;

    public CategoriaController(AlphaEssenceContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categorias = await _context.Categorias
            .Include(c => c.Suplementos)
            .OrderBy(c => c.Nome)
            .ToListAsync();
        return View(categorias);
    }

    [HttpGet]
    [Authorize(Policy = "PodeCriarCategoria")]
    public IActionResult Criar()
    {
        return View(new Categoria());
    }

    [HttpPost]
    [Authorize(Policy = "PodeCriarCategoria")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Categoria categoria, IFormFile? imagemFile)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome))
        {
            ModelState.AddModelError("Nome", "O nome Ã© obrigatÃ³rio.");
            return View(categoria);
        }

        if (imagemFile != null && imagemFile.Length > 0)
        {
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "categorias");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imagemFile.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imagemFile.CopyToAsync(stream);

            categoria.Imagem = $"/img/categorias/{fileName}";
        }

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Categoria criada com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "PodeEditarCategoria")]
    public async Task<IActionResult> Editar(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null) return NotFound();
        return View(categoria);
    }

    [HttpPost]
    [Authorize(Policy = "PodeEditarCategoria")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, Categoria categoria, IFormFile? imagemFile)
    {
        var cat = await _context.Categorias.FindAsync(id);
        if (cat == null) return NotFound();

        if (string.IsNullOrWhiteSpace(categoria.Nome))
        {
            ModelState.AddModelError("Nome", "O nome Ã© obrigatÃ³rio.");
            return View(cat);
        }

        cat.Nome = categoria.Nome;
        cat.Descricao = categoria.Descricao;

        if (imagemFile != null && imagemFile.Length > 0)
        {
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "categorias");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imagemFile.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imagemFile.CopyToAsync(stream);

            cat.Imagem = $"/img/categorias/{fileName}";
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Categoria atualizada!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = "PodeExcluirCategoria")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var cat = await _context.Categorias
            .Include(c => c.Suplementos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cat == null) return NotFound();

        if (cat.Suplementos.Any())
        {
            TempData["Erro"] = $"NÃ£o Ã© possÃ­vel excluir: existem {cat.Suplementos.Count} produto(s) nesta categoria.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categorias.Remove(cat);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Categoria excluÃ­da!";
        return RedirectToAction(nameof(Index));
    }
}
