using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Oid85.FinMarket.Momentum.Application.Interfaces.Repositories;
using Oid85.FinMarket.Momentum.Core.Models;
using Oid85.FinMarket.Momentum.Infrastructure.Database.Entities;

namespace Oid85.FinMarket.Momentum.Infrastructure.Database.Repositories
{
    public class PortfolioSettingRepository(
        IDbContextFactory<MomentumContext> contextFactory)
        : IPortfolioSettingRepository
    {
        public async Task<PortfolioSetting?> GetAsync(string name)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            var entity = await context.PortfolioSettingEntities.FirstOrDefaultAsync(x => x.Name == name);

            if (entity is null)
                return null;

            return Map(entity);
        }

        public async Task EditMoneySumAsync(string name, double moneySum)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            await context.PortfolioSettingEntities
                .Where(x => x.Name == name)
                .ExecuteUpdateAsync(x => x
                        .SetProperty(entity => entity.MoneySum, moneySum));

            await context.SaveChangesAsync();
        }

        private static PortfolioSetting Map(PortfolioSettingEntity entity) => 
            new()
            {
                Name = entity.Name,
                TickerListName = entity.TickerListName,
                Tickers = JsonSerializer.Deserialize<List<string>>(entity.Tickers)!,
                StrategyParams = JsonSerializer.Deserialize<StrategyParams>(entity.StrategyParams)!,
                MoneySum = entity.MoneySum,
                Leverage = entity.Leverage
            };

    }
}
