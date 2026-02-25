using System.Linq;
using Microsoft.AspNetCore.Hosting;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Web.Helpers
{
    public static class ProdutoFileSystemHelper
    {
        /// <summary>
        /// Tenta resolver a imagem principal do produto procurando no sistema de arquivos.
        /// Se a URL apontar para uma pasta ou estiver quebrada, tenta achar uma imagem válida.
        /// </summary>
        public static void ResolverImagemPrincipal(Produto p, IWebHostEnvironment env)
        {
            if (p == null || env == null || string.IsNullOrWhiteSpace(env.WebRootPath)) return;

            // 1. Check if direct path exists
            if (!string.IsNullOrEmpty(p.ImagemUrl))
            {
                var checkPath = System.IO.Path.Combine(env.WebRootPath, p.ImagemUrl.TrimStart('/', '\\'));
                if (System.IO.File.Exists(checkPath)) return;
                
                if (System.IO.Directory.Exists(checkPath))
                {
                    string? found = TryFindImageInFolder(checkPath, p.ImagemUrl.TrimStart('/', '\\'));
                    if (found != null) { p.ImagemUrl = "/" + found; return; }
                }
            }

            // 2. Fuzzy Search
            try 
            {
                var imgRoot = System.IO.Path.Combine(env.WebRootPath, "img");
                if (System.IO.Directory.Exists(imgRoot))
                {
                    var catDirs = System.IO.Directory.GetDirectories(imgRoot);
                    foreach(var cat in catDirs) 
                    {
                        var prodDirs = System.IO.Directory.GetDirectories(cat);
                        foreach(var pd in prodDirs) 
                        {
                            var dName = System.IO.Path.GetFileName(pd);
                            if (SaoNomesSimilares(dName, p.Nome)) 
                            {
                                string relToWebRoot = System.IO.Path.GetRelativePath(env.WebRootPath, pd).Replace("\\", "/");
                                string? found = TryFindImageInFolder(pd, relToWebRoot);
                                if (found != null) { p.ImagemUrl = "/" + found; return; }
                            }
                        }
                    }
                }
            } 
            catch { /* Ignore IO errors */ }
        }

        private static string? TryFindImageInFolder(string absolutePath, string relativePathFromRoot)
        {
            try
            {
                // Try top-level images first
                var imgs = System.IO.Directory.GetFiles(absolutePath, "*.*")
                    .Where(s => s.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) || 
                                s.EndsWith(".jpeg", System.StringComparison.OrdinalIgnoreCase) ||
                                s.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) || 
                                s.EndsWith(".webp", System.StringComparison.OrdinalIgnoreCase))
                    .OrderBy(s => s)
                    .ToList();

                if (imgs.Any())
                {
                    return relativePathFromRoot.Replace("\\", "/").TrimEnd('/') + "/" + System.IO.Path.GetFileName(imgs[0]);
                }

                // Try subfolders (flavors)
                var subs = System.IO.Directory.GetDirectories(absolutePath);
                foreach (var sub in subs)
                {
                    var subImgs = System.IO.Directory.GetFiles(sub, "*.*")
                        .Where(s => s.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) || 
                                    s.EndsWith(".jpeg", System.StringComparison.OrdinalIgnoreCase) ||
                                    s.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) || 
                                    s.EndsWith(".webp", System.StringComparison.OrdinalIgnoreCase))
                        .OrderBy(s => s)
                        .ToList();

                    if (subImgs.Any())
                    {
                        var fName = System.IO.Path.GetFileName(sub);
                        return relativePathFromRoot.Replace("\\", "/").TrimEnd('/') + "/" + fName + "/" + System.IO.Path.GetFileName(subImgs[0]);
                    }
                }
            }
            catch { }
            return null;
        }

        public static bool SaoNomesSimilares(string dirName, string prodName)
        {
            if (string.IsNullOrWhiteSpace(dirName) || string.IsNullOrWhiteSpace(prodName)) return false;
            
            string Normalize(string s) => System.Text.RegularExpressions.Regex.Replace(s, @"[^a-zA-Z0-9]", "").ToLower();
            
            var nDir = Normalize(dirName);
            var nProd = Normalize(prodName);

            // Ex: "PowerProteinBar90g" contem "PowerProteinBar" ou vice-versa
            return nDir.Contains(nProd) || nProd.Contains(nDir);
        }
    }
}
