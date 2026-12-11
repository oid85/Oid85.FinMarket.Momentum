using Oid85.FinMarket.Momentum.Core.Models;

namespace Oid85.FinMarket.Momentum.Application.Interfaces.Repositories
{
    public interface IPortfolioSettingRepository
    {
        Task<PortfolioSetting?> GetAsync(string name);
        Task EditMoneySumAsync(string name, double totalSum);
    }
}
