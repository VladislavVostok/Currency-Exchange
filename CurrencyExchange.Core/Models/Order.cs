using System;

namespace CurrencyExchange.Core.Models
{
    public enum OrderType
    {
        Buy,
        Sell
    }

    public enum OrderStatus
    {
        Pending,
        Executed,
        Canceled,
        Failed
    }

    public class Order
    {
        public string Id { get; set; }
        public string CurrencyPair { get; set; } 
        public OrderType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public OrderStatus Status { get; set; }


    }
}
