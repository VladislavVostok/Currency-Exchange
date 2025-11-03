namespace CurrencyExchange.Core.Models
{
    public class Currency
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal CurrentPrice { get; set; }
    }
}
