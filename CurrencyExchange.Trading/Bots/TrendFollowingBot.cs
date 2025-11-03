using CurrencyExchange.Core.Interfaces;
using CurrencyExchange.Core.Models;
using CurrencyExchange.Trading.Interfaces;
using System;
using System.Collections.Generic;

namespace CurrencyExchange.Trading.Bots
{
    public class TrendFollowingBot : ITradingBot
    {
        public string Name => "Trend Following Bot";
        public decimal TotalProfit { get; private set; }

        private readonly ICurrencyExchangeService _exchange;
        private readonly Dictionary<string, decimal> _lastPrices;
        private bool _isRunning;

        public TrendFollowingBot(ICurrencyExchangeService exchange)
        {
            _exchange = exchange;
            _lastPrices = new Dictionary<string, decimal>();
        }

        public void Start()
        {
            _isRunning = true;
            _exchange.OnPriceUpdate += HandlePriceUpdate;
        }

        public void Stop()
        {
            _isRunning = false;
            _exchange.OnPriceUpdate -= HandlePriceUpdate;
        }

        private void HandlePriceUpdate(string currencyPair, decimal newPrice)
        {
            if (!_isRunning) return;

            if (_lastPrices.ContainsKey(currencyPair))
            {
                var lastPrice = _lastPrices[currencyPair];
                var change = (newPrice - lastPrice) / lastPrice * 100;

                // Следуем за трендом: покупаем при росте, продаем при падении
                if (change > 0.3m) // Рост на 0.3%
                {
                    var order = new Order
                    {
                        CurrencyPair = currencyPair,
                        Type = OrderType.Buy,
                        Amount = 1000,
                        Price = newPrice
                    };

                    _exchange.PlaceOrder(order);
                    Console.WriteLine($"{Name}: Продажа {currencyPair} (Тред: {change:F2}%)");
                }
            }

            _lastPrices[currencyPair] = newPrice;
        }
    }
}