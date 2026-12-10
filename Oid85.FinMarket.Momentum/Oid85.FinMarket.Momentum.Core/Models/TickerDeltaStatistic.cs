namespace Oid85.FinMarket.Momentum.Core.Models
{
    public class TickerDeltaStatistic
    {
        public int Number { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public double Delta { get; set; } = 0.0;
        public List<DiagramSeries> DiagramSeries { get; set; } = [];
    }
}
