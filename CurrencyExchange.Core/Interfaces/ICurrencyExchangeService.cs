using CurrencyExchange.Core.Models;
using System.Collections.Generic;

namespace CurrencyExchange.Core.Interfaces
{
    public delegate void PriceUpdateHandler(string currencyPair, decimal newPrice);
    public delegate void OrderExecutedHandler(Order order);
    public delegate void MarketDataHandler(string message);

    public interface ICurrencyExchangeService
    {
        event PriceUpdateHandler OnPriceUpdate;
        event OrderExecutedHandler OnOrderExecuted;
        event MarketDataHandler OnMarketData;

        void PlaceOrder(Order order);
        Currency GetCurrencyInfo(string pair);
        List<Currency> GetAllCurrencies();
        List<Order> GetOrderHistory();
        void StartTrading();

    }
}
