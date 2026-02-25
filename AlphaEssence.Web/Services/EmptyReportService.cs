using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Web.Models;

namespace AlphaEssence.Web.Services
{
    public class EmptyReportService : IReportService
    {
        public Task<DashboardReportVm> GetDashboardAsync(DateTime? start = null, DateTime? end = null)
        {
            return Task.FromResult(new DashboardReportVm());
        }

        public Task<IReadOnlyList<ReportSeriesPoint>> GetSalesSeriesAsync(DateTime? start = null, DateTime? end = null)
        {
            return Task.FromResult((IReadOnlyList<ReportSeriesPoint>)new List<ReportSeriesPoint>());
        }

        public Task<IReadOnlyList<ReportSeriesPoint>> GetUsersSeriesAsync(DateTime? start = null, DateTime? end = null)
        {
            return Task.FromResult((IReadOnlyList<ReportSeriesPoint>)new List<ReportSeriesPoint>());
        }

        public Task<IReadOnlyList<ReportSeriesPoint>> GetTrafficSeriesAsync(DateTime? start = null, DateTime? end = null)
        {
            return Task.FromResult((IReadOnlyList<ReportSeriesPoint>)new List<ReportSeriesPoint>());
        }

        public Task<IReadOnlyList<ReportSeriesPoint>> GetConversionSeriesAsync(DateTime? start = null, DateTime? end = null)
        {
            return Task.FromResult((IReadOnlyList<ReportSeriesPoint>)new List<ReportSeriesPoint>());
        }

        public Task<IReadOnlyList<ReportSeriesPoint>> GetProfitSeriesAsync(DateTime? start = null, DateTime? end = null)
        {
            return Task.FromResult((IReadOnlyList<ReportSeriesPoint>)new List<ReportSeriesPoint>());
        }
    }
}
