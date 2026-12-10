using Oid85.FinMarket.Momentum.Application.Helpers;
using Oid85.FinMarket.Momentum.Application.Models;
using Oid85.FinMarket.Momentum.Common.Extensions;
using Oid85.FinMarket.Momentum.Common.KnownConstants;
using Oid85.FinMarket.Momentum.Core.Models;
using Oid85.FinMarket.Momentum.Core.Responses;
using Skender.Stock.Indicators;

namespace Oid85.FinMarket.Momentum.Application.Mapping;

public static class ApplicationMapper
{
    public static MonitorResponse ToMonitorResponse(Strategy strategy) => 
        new ()
        {
            Period = strategy.Period,
            Description = strategy.GetDescription(),
            Messages = [.. strategy.Messages.OrderByDescending(x => x.Date)],
            TotalSumLife = strategy.TotalSumLife,
            EquitySeries = [strategy.EquitySeries, strategy.MoneySeries, strategy.DrawdownSeries],
            ShortEquitySeries = [strategy.ShortEquitySeries],            
            PriceSeries = strategy.GetPriceSeries(),
            PriceWithStopSeries = strategy.GetPriceWithStopSeries(),
            CurrentPositions = strategy.GetCurrentPositions(),
            Yield = strategy.AnnualYieldReturn,
            Yield2021 = DiagramSeriesHelper.GetYearPercentageYield(strategy.EquitySeries, 2021),
            Yield2022 = DiagramSeriesHelper.GetYearPercentageYield(strategy.EquitySeries, 2022),
            Yield2023 = DiagramSeriesHelper.GetYearPercentageYield(strategy.EquitySeries, 2023),
            Yield2024 = DiagramSeriesHelper.GetYearPercentageYield(strategy.EquitySeries, 2024),
            Yield2025 = DiagramSeriesHelper.GetYearPercentageYield(strategy.EquitySeries, 2025),
            Yield2026 = DiagramSeriesHelper.GetYearPercentageYield(strategy.EquitySeries, 2026),
            YieldYear = DiagramSeriesHelper.GetPercentageYield(strategy.EquitySeries, 365),
            YieldQuarter = DiagramSeriesHelper.GetPercentageYield(strategy.EquitySeries, 90),
            YieldMonth = DiagramSeriesHelper.GetPercentageYield(strategy.EquitySeries, 30),
            YieldWeek = DiagramSeriesHelper.GetPercentageYield(strategy.EquitySeries, 7),
            MaxDrawdownPercent = strategy.MaxDrawdownPercent,
            CurrentDrawdownPercent = strategy.GetCurrentDrawdown(),
            TickerStopStatistics = strategy.GetTickerStatistics(),
            TickerDeltaStatistics = GetTickerDeltaStatistics(strategy.Tickers, strategy.Period, strategy.CandleData)
        };

    private static List<TickerDeltaStatistic> GetTickerDeltaStatistics(List<string> tickers, int period, Dictionary<string, List<Candle>> candleData)
    {
        var statistics = new List<TickerDeltaStatistic>();

        var from = DateOnly.FromDateTime(DateTime.Today.AddDays(-1 * period));
        var to = DateOnly.FromDateTime(DateTime.Today);

        foreach (var ticker in tickers.Where(x => x != KnownTickers.MON))
        {
            var candles = candleData[ticker].Where(x => x.Date >= from && x.Date <= to).ToList();
            double delta = GetDeltaPercent(candles);

            var priceSeries = new DiagramSeries
            {
                Name = $"{ticker}, Delta {delta} %",
                Color = delta > 0.0 ? KnownColors.Green : KnownColors.Red,
                ColorFill = delta > 0.0 ? KnownColors.LightGreen : KnownColors.LightRed,
                Data = [.. candles.Select(x => new DateValue<double?> { Date = x.Date, Value = x.Close })]
            };

            statistics.Add(
                new TickerDeltaStatistic
                {
                    Ticker = ticker,
                    Delta = delta,
                    DiagramSeries = [priceSeries]
                });
        }

        var orderedStatistics = statistics.OrderByDescending(x => x.Delta).ToList();

        for (int i = 0; i < orderedStatistics.Count; i++) 
            orderedStatistics[i].Number = i + 1;

        return orderedStatistics;
    }

    private static double GetDeltaPercent(List<Candle> candles) => 
        candles.Count < 2 ? 0.0 : ((candles[^1].Close - candles[0].Close) / candles[0].Close * 100.0).RoundTo(2);

    public static StrategyExecuteResult ToStrategyExecuteResult(Strategy strategy) =>
        new()
        {
            StrategyName = strategy.Name,
            StartDate = strategy.From,
            EndDate = strategy.To,
            Tickers = strategy.Tickers,
            RecoveryFactor = strategy.RecoveryFactor,
            NetProfit = strategy.NetProfit,
            MaxDrawdownPercent = strategy.MaxDrawdownPercent,
            StartMoney = strategy.StartMoneySum,
            EndMoney = strategy.EndMoneySum,
            TotalReturn = strategy.TotalReturn,
            AnnualYieldReturn = strategy.AnnualYieldReturn,
            EquityCurve = strategy.EquitySeries.Data
        };
}