using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Web.Models;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Dtos;


namespace AlphaEssence.Web.Services
{
    /// <summary>Contratos de serviços usados pela camada Web.</summary>

    public interface IPromotionsService
    {
        /// <summary>Lista cupons ativos.</summary>
        Task<IEnumerable<CouponVm>> GetCouponsAsync();

        /// <summary>Adiciona/atualiza um cupom.</summary>
        /// <param name="model">Cupom a persistir em memória.</param>
        Task<bool> AddOrUpdateCouponAsync(CouponVm model);

        /// <summary>Exclui um cupom pelo código.</summary>
        /// <param name="codigo">Código do cupom.</param>
        Task<bool> DeleteCouponAsync(string codigo);

        /// <summary>Obtém configurações do banner da Home.</summary>
        Task<HomeBannerSettings> GetHomeBannerAsync();

        /// <summary>Salva configurações do banner da Home.</summary>
        /// <param name="settings">Configurações de exibição.</param>
        Task<bool> SaveHomeBannerAsync(HomeBannerSettings settings);

        /// <summary>Obtém um cupom válido pelo código.</summary>
        /// <param name="codigo">Código informado pelo usuário.</param>
        /// <returns>Modelo de cupom ou null.</returns>
        Task<CouponVm?> GetCouponAsync(string codigo);
    }

    public interface IReportService
    {
        /// <summary>Relatório resumido do dashboard no período.</summary>
        /// <param name="start">Início do período (opcional).</param>
        /// <param name="end">Fim do período (opcional).</param>
        Task<DashboardReportVm> GetDashboardAsync(DateTime? start = null, DateTime? end = null);

        /// <summary>Série temporal de vendas.</summary>
        Task<IReadOnlyList<ReportSeriesPoint>> GetSalesSeriesAsync(DateTime? start = null, DateTime? end = null);

        /// <summary>Série temporal de usuários.</summary>
        Task<IReadOnlyList<ReportSeriesPoint>> GetUsersSeriesAsync(DateTime? start = null, DateTime? end = null);

        /// <summary>Série temporal de tráfego.</summary>
        Task<IReadOnlyList<ReportSeriesPoint>> GetTrafficSeriesAsync(DateTime? start = null, DateTime? end = null);

        /// <summary>Série temporal de conversão.</summary>
        Task<IReadOnlyList<ReportSeriesPoint>> GetConversionSeriesAsync(DateTime? start = null, DateTime? end = null);

        /// <summary>Série temporal de lucro.</summary>
        Task<IReadOnlyList<ReportSeriesPoint>> GetProfitSeriesAsync(DateTime? start = null, DateTime? end = null);
    }
}

