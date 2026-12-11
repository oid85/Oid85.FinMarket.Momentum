namespace Oid85.FinMarket.Momentum.Core.Requests
{
    public class EditPortfolioTotalSumRequest
    {        
        public double TotalSum { get; set; }
        public string PortfolioName { get; set; } = string.Empty;
    }
}
