namespace Oid85.FinMarket.Momentum.Core.Models
{
    public class StrategyParams
    {
        public int Period { get; set; }
        public int CountTopTickers { get; set; }
        public List<int> RebalanceDays { get; set; } = [];
    }
}
