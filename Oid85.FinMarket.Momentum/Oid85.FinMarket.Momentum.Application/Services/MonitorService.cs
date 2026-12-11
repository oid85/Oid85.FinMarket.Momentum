using Microsoft.Extensions.DependencyInjection;
using Oid85.FinMarket.Momentum.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Momentum.Application.Interfaces.Repositories;
using Oid85.FinMarket.Momentum.Application.Interfaces.Services;
using Oid85.FinMarket.Momentum.Application.Models;
using Oid85.FinMarket.Momentum.Core.Models;
using Oid85.FinMarket.Momentum.Core.Requests;
using Oid85.FinMarket.Momentum.Core.Responses;
using static Oid85.FinMarket.Momentum.Application.Mapping.ApplicationMapper;
using static Oid85.FinMarket.Momentum.Application.Mapping.TerminalMapper;
using static Oid85.FinMarket.Momentum.Common.KnownConstants.KnownTickers;

namespace Oid85.FinMarket.Momentum.Application.Services
{
    public class MonitorService(
        IPortfolioSettingRepository portfolioSettingRepository,
        IDataService dataService,        
        ITraderFinamApiClient traderFinamApiClient,
        IServiceProvider serviceProvider)
        : IMonitorService
    {
        public async Task<MonitorResponse> MonitorVersionAsync(MonitorRequest request)
        {
            var portfolioSettings = await portfolioSettingRepository.GetAsync(request.MomentumVersion);

            var tickers = portfolioSettings!.Tickers;

            var strategy = serviceProvider.GetRequiredKeyedService<Strategy>($"{request.MomentumVersion}");

            strategy.Period = portfolioSettings.StrategyParams.Period;
            strategy.CountTopTickers = portfolioSettings.StrategyParams.CountTopTickers;
            strategy.RebalanceDays = portfolioSettings.StrategyParams.RebalanceDays;            

            strategy.StartMoneySum = portfolioSettings.MoneySum;         

            var from = new DateOnly(2021, 2, 1);
            var to = DateOnly.FromDateTime(DateTime.Today);

            strategy.From = from;
            strategy.To = to;

            var candleData = await dataService.GetCandleDataAsync(tickers);
            candleData.TryAdd(MON, await dataService.GetMoneyEquivalentCandlesAsync(from, to));
            strategy.CandleData = candleData;
            
            var instrumentData = await dataService.GetInstrumentDataAsync(tickers);
            strategy.PositionData = tickers.ToDictionary(k => k, v => new PositionData { Ticker = v, Lot = instrumentData[v].Lot ?? 1 });
            strategy.PositionData.TryAdd(MON, new PositionData { Ticker = MON, Lot = 1 });

            strategy.TotalSumLife = portfolioSettings.MoneySum;
            
            strategy.TradingProcessor = new TradingProcessor
            {
                CandleData = candleData,
                InstrumentData = instrumentData,
                Tickers = tickers,
                StartMoneySum = portfolioSettings.MoneySum
            };

            strategy.TradingProcessor.Reset();

            strategy.Execute();

            return ToMonitorResponse(strategy);
        }

        public async Task<EditPortfolioTotalSumResponse> EditPortfolioTotalSumAsync(EditPortfolioTotalSumRequest request)
        {
            await portfolioSettingRepository.EditMoneySumAsync(request.PortfolioName, request.TotalSum);
            return new();
        }

        public async Task<TerminalResponse> TerminalAsync(TerminalRequest request)
        {
            var portfolioInfoResult = (await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RK3DV" })).Result;
            var outboxTaskListResult = (await traderFinamApiClient.GetOutboxTaskListAsync(new())).Result;

            double totalSumLife = Convert.ToDouble(portfolioInfoResult.TotalSum);

            await portfolioSettingRepository.EditMoneySumAsync(request.MomentumVersion, totalSumLife);

            var monitorResponse = await MonitorVersionAsync(new MonitorRequest { MomentumVersion = request.MomentumVersion });

            if (monitorResponse.CurrentPositions.Select(x => x.Ticker).Contains(MON))
                monitorResponse.CurrentPositions.Find(x => x.Ticker == MON)!.Ticker = FMMM;

            return ToTerminalResponse(monitorResponse, portfolioInfoResult, outboxTaskListResult);
        }
    }
}
