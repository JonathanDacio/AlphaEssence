using System.Linq;

namespace AlphaEssence.Application.Abstractions
{
    // Estrutura de paginação simples para consultas de catálogo.
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}