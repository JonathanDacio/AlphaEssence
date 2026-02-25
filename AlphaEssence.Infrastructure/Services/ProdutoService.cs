using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Repositories;

namespace AlphaEssence.Infrastructure.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Produto>> ObterTodosProdutosAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<Produto?> ObterProdutoPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<Produto> CriarAsync(Produto novo)
        {
            return await _repository.CriarAsync(novo);
        }

        public async Task<bool> AtualizarAsync(Produto produto)
        {
            return await _repository.AtualizarAsync(produto);
        }

        public async Task<bool> RemoverAsync(int id)
        {
            return await _repository.RemoverAsync(id);
        }

        public async Task<bool> RemoverImagemAsync(int id)
        {
            return await _repository.RemoverImagemAsync(id);
        }
    }
}
