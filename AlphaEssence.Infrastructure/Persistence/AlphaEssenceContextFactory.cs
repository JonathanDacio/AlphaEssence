using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace AlphaEssence.Infrastructure.Persistence
{
    public class AlphaEssenceContextFactory : IDesignTimeDbContextFactory<AlphaEssenceContext>
    {
        public AlphaEssenceContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AlphaEssenceContext>();
            
            // Hardcoded for reliable migration execution in development environment
            // This bypasses complex configuration path resolution during design-time
            var connectionString = "Server=(localdb)\\mssqllocaldb;Database=AlphaEssenceDb;Trusted_Connection=True;MultipleActiveResultSets=true";
            
            optionsBuilder.UseSqlServer(connectionString);

            return new AlphaEssenceContext(optionsBuilder.Options);
        }
    }
}
