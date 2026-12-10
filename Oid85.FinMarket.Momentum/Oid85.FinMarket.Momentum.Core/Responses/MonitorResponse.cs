using Oid85.FinMarket.Momentum.Core.Models;

namespace Oid85.FinMarket.Momentum.Core.Responses
{
    public class MonitorResponse
    {
        public int Period { get; set; }
        public List<string> Description { get; set; } = [];
        public List<DiagramSeries> EquitySeries { get; set; } = [];
        public List<DiagramSeries> ShortEquitySeries { get; set; } = [];
        public List<DiagramSeries> PriceSeries { get; set; } = [];
        public List<List<DiagramSeries>> PriceWithStopSeries { get; set; } = [];
        public List<CurrentPosition> CurrentPositions { get; set; } = [];
        public List<MomentumMessage> Messages { get; set; } = [];
        public List<TickerStopStatistic> TickerStopStatistics { get; set; } = [];
        public List<TickerDeltaStatistic> TickerDeltaStatistics { get; set; } = [];
        public double Yield { get; set; }
        public double Yield2021 { get; set; }
        public double Yield2022 { get; set; }
        public double Yield2023 { get; set; }
        public double Yield2024 { get; set; }
        public double Yield2025 { get; set; }
        public double Yield2026 { get; set; }
        public double YieldYear { get; set; }
        public double YieldQuarter { get; set; }
        public double YieldMonth { get; set; }
        public double YieldWeek { get; set; }
        public double MaxDrawdownPercent { get; set; }
        public double CurrentDrawdownPercent { get; set; }
        public double TotalSumLife { get; set; }
    }
}
