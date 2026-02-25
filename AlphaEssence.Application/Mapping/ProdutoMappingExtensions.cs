using System.Linq;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Mapping
{
    /// <summary>
    /// Extensões de mapeamento entre Produto do domínio e DTOs da camada de Aplicação.
    /// </summary>
    public static class ProdutoMappingExtensions
    {
        /// <summary>
        /// Converte uma entidade de domínio <see cref="Produto"/> para <see cref="ProdutoDto"/>.
        /// </summary>
        /// <param name="p">Produto do domínio.</param>
        /// <returns>DTO equivalente para transporte entre camadas.</returns>
        public static ProdutoDto ToDto(this Produto p)
        {
            if (p == null) throw new System.ArgumentNullException(nameof(p));

            return new ProdutoDto
            {
                Id = p.Id,
                Nome = p.Nome,
                ImagemUrl = p.ImagemUrl,
                Descricao = p.Descricao,
                Preco = p.Preco,
                TextoParcelas = p.TextoParcelas,
                PrecoPix = p.PrecoPix,
                Avaliacao = p.Avaliacao,

                Categoria = p.Categoria,
                Beneficios = p.Beneficios?.ToList() ?? new System.Collections.Generic.List<string>(),
                Variacoes = p.Variacoes?.Select(v => new ProdutoVariacaoDto
                {
                    Nome = v.Nome,
                    Imagens = v.Imagens?.ToList() ?? new System.Collections.Generic.List<string>()
                }).ToList() ?? new System.Collections.Generic.List<ProdutoVariacaoDto>()
            };
        }

        /// <summary>
        /// Converte um <see cref="ProdutoDto"/> em uma entidade de domínio <see cref="Produto"/>.
        /// </summary>
        /// <param name="dto">DTO do produto.</param>
        /// <returns>Entidade de domínio equivalente.</returns>
        public static Produto ToDomain(this ProdutoDto dto)
        {
            if (dto == null) throw new System.ArgumentNullException(nameof(dto));

            return new Produto
            {
                Id = dto.Id,
                Nome = dto.Nome,
                ImagemUrl = dto.ImagemUrl,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                TextoParcelas = dto.TextoParcelas,
                PrecoPix = dto.PrecoPix,
                Avaliacao = dto.Avaliacao,

                Categoria = dto.Categoria,
                Beneficios = dto.Beneficios?.ToList() ?? new System.Collections.Generic.List<string>(),
                Variacoes = dto.Variacoes?.Select(v => new ProdutoVariacao
                {
                    Nome = v.Nome,
                    Imagens = v.Imagens?.ToList() ?? new System.Collections.Generic.List<string>()
                }).ToList() ?? new System.Collections.Generic.List<ProdutoVariacao>()
            };
        }
    }
}