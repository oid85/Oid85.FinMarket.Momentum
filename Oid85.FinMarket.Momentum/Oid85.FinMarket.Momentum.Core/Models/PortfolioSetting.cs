namespace Oid85.FinMarket.Momentum.Core.Models
{
    public class PortfolioSetting
    {
        public string Name { get; set; } = string.Empty;
        public string TickerListName { get; set; } = string.Empty;
        public StrategyParams StrategyParams { get; set; } = new ();
        public List<string> Tickers { get; set; } = [];
        public double MoneySum { get; set; }
        public double Leverage { get; set; }
    }
}
