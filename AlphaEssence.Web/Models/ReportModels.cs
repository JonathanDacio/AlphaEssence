using System;
using System.Collections.Generic;

namespace AlphaEssence.Web.Models
{
    public class ReportSeriesPoint
    {
        public DateTime Date { get; set; }
        public double Value { get; set; }
    }

    public class MetricSummary
    {
        public string Title { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public double Total { get; set; }
        public double Avg { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public double Trend { get; set; }
    }

    public class DashboardReportVm
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public MetricSummary SalesSummary { get; set; } = new();
        public MetricSummary UsersSummary { get; set; } = new();
        public MetricSummary TrafficSummary { get; set; } = new();
        public MetricSummary ConversionSummary { get; set; } = new();
        public MetricSummary ProfitSummary { get; set; } = new();

        public IReadOnlyList<ReportSeriesPoint> SalesSeries { get; set; } = Array.Empty<ReportSeriesPoint>();
        public IReadOnlyList<ReportSeriesPoint> UsersSeries { get; set; } = Array.Empty<ReportSeriesPoint>();
        public IReadOnlyList<ReportSeriesPoint> TrafficSeries { get; set; } = Array.Empty<ReportSeriesPoint>();
        public IReadOnlyList<ReportSeriesPoint> ConversionSeries { get; set; } = Array.Empty<ReportSeriesPoint>();
        public IReadOnlyList<ReportSeriesPoint> ProfitSeries { get; set; } = Array.Empty<ReportSeriesPoint>();
    }
}
