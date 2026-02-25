using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize(Policy = "PodeVisualizarBanner")]
    [Area("Admin")]
public class BannersController : Controller
    {
        private readonly AlphaEssenceContext _context;
        private readonly IWebHostEnvironment _env;

        public BannersController(AlphaEssenceContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Banners.OrderBy(b => b.Ordem).ToListAsync());
        }

        [HttpGet]
        [Authorize(Policy = "PodeCriarBanner")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarBanner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Banner banner, IFormFile? desktopFile, IFormFile? mobileFile)
        {
            if (desktopFile == null || mobileFile == null)
            {
                ModelState.AddModelError("", "As imagens Desktop e Mobile sÃ£o obrigatÃ³rias.");
                return View(banner);
            }

            if (ModelState.IsValid)
            {
                banner.DesktopImageUrl = await SaveFile(desktopFile);
                banner.MobileImageUrl = await SaveFile(mobileFile);
                
                _context.Add(banner);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(banner);
        }

        [HttpGet]
        [Authorize(Policy = "PodeEditarBanner")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return NotFound();
            return View(banner);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarBanner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Banner banner, IFormFile? desktopFile, IFormFile? mobileFile)
        {
            if (id != banner.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Preserve old images if new ones aren't uploaded
                    var oldBanner = await _context.Banners.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
                    
                    if (desktopFile != null) 
                        banner.DesktopImageUrl = await SaveFile(desktopFile);
                    else
                        banner.DesktopImageUrl = oldBanner?.DesktopImageUrl ?? "";

                    if (mobileFile != null)
                        banner.MobileImageUrl = await SaveFile(mobileFile);
                    else
                        banner.MobileImageUrl = oldBanner?.MobileImageUrl ?? "";

                    _context.Update(banner);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BannerExists(banner.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(banner);
        }

        [HttpGet]
        [Authorize(Policy = "PodeExcluirBanner")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var banner = await _context.Banners.FirstOrDefaultAsync(m => m.Id == id);
            if (banner == null) return NotFound();

            return View(banner);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = "PodeExcluirBanner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner != null)
            {
                // Optional: Delete physical files
                _context.Banners.Remove(banner);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BannerExists(int id)
        {
            return _context.Banners.Any(e => e.Id == id);
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(_env.WebRootPath, "img", "BANNER", "Dynamic");
            
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            
            var filePath = Path.Combine(path, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            
            return $"/img/BANNER/Dynamic/{fileName}";
        }
    }
}
