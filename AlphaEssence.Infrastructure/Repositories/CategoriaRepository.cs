using AlphaEssence.Domain.Entities;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AlphaEssenceContext _context;

    public CategoriaRepository(AlphaEssenceContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Categoria>> ListarTodasAsync()
    {
        return await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<Categoria?> ObterPorIdAsync(int id)
    {
        return await _context.Categorias.FindAsync(id);
    }

    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task<bool> AtualizarAsync(Categoria categoria)
    {
        // Check existence first without tracking to avoid conflicts
        var exists = await _context.Categorias
            .AsNoTracking()
            .AnyAsync(c => c.Id == categoria.Id);
        
        if (!exists) return false;

        // Detach any tracked instance to avoid EF Core tracking conflict
        var tracked = _context.ChangeTracker.Entries<Categoria>()
            .FirstOrDefault(e => e.Entity.Id == categoria.Id);
        if (tracked != null)
            tracked.State = Microsoft.EntityFrameworkCore.EntityState.Detached;

        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync();
        
        // Return true as long as entity exists (0 changes = data was already the same, still success)
        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var existing = await _context.Categorias.FindAsync(id);
        if (existing == null) return false;

        _context.Categorias.Remove(existing);
        return await _context.SaveChangesAsync() > 0;
    }
}
