using CurrencyExchange.Core.Interfaces;
using CurrencyExchange.Core.Models;
using CurrencyExchange.Trading.Interfaces;
using System;

namespace CurrencyExchange.Trading.Bots
{
    public class SimpleArbitrageBot : ITradingBot
    {
        public string Name => "Бот арбитража!";
        public decimal TotalProfit { get; private set; }

        private readonly ICurrencyExchangeService _exchange;
        private bool _isRunning;

        public SimpleArbitrageBot(ICurrencyExchangeService exchange)
        {
            _exchange = exchange;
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

            // Простая арбитражная стратегия
            if (currencyPair == "USD/EUR" && newPrice < 0.84m)
            {
                var order = new Order
                {
                    CurrencyPair = currencyPair,
                    Type = OrderType.Buy,
                    Amount = 5000,
                    Price = newPrice
                };

                _exchange.PlaceOrder(order);
                Console.WriteLine($"{Name}: Покупка {currencyPair} по {newPrice} (Арбитраж)");
            }
        }
    }
}