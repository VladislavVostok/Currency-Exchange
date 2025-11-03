using CurrencyExchange.Core.Models;
using CurrencyExchange.Core.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CurrencyExchange.Core.Services
{
    public class CurrencyExchangeService: ICurrencyExchangeService
    {
        public event PriceUpdateHandler OnPriceUpdate;
        public event OrderExecutedHandler OnOrderExecuted;
        public event MarketDataHandler OnMarketData;

        private readonly ConcurrentDictionary<string, Currency> _currencies;
        private readonly List<Order> _orderHistory;
        private readonly Random _random;


        public CurrencyExchangeService( ConcurrentDictionary<string, Currency> currencies, List<Order> orderHistory )
        {

            _currencies = currencies;
            _orderHistory = orderHistory;
            _random = new Random();
        }


        private void InitializeCurrencies()
        {
            _currencies["USD/EUR"] = new Currency { Code = "USD/EUR", Name = "US Dollar to Euro", CurrentPrice = 0.85m };
            _currencies["USD/GBP"] = new Currency { Code = "USD/GBP", Name = "US Dollar to Pound", CurrentPrice = 1.4m };
            _currencies["EUR/GBP"] = new Currency { Code = "EUR/GBP", Name = "Euro to Pound", CurrentPrice = 110000.54m };
            _currencies["BTC/USD"] = new Currency { Code = "BTC/USD", Name = "Bitcoin to USD", CurrentPrice = 0.85m };
        }

        public void StartTrading()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    await SimulatePriceChanges();
                    await Task.Delay(2000);
                }
            });
        }

        private async Task SimulatePriceChanges()
        {
            foreach(var currency in _currencies.Values)
            {
                var changePercent = (_random.NextDouble() * 5 - 1) / 100;
                var change = currency.CurrentPrice * (decimal)changePercent;
                currency.CurrentPrice += change;

                OnPriceUpdate?.Invoke(currency.Code, Math.Round(currency.CurrentPrice, 4));
            }
            OnMarketData?.Invoke($"Данные на рынке изменились в {DateTime.UtcNow.AddHours(3):T}");
        }

        public void PlaceOrder(Order order) {
            order.Id = Guid.NewGuid().ToString();
            order.CreatedAt = DateTime.Now;
            order.Status = OrderStatus.Pending;



            OnMarketData?.Invoke($"Новый ордер размещен: {order.Type} {order.Amount} {order.CurrencyPair} по {order.Price} цене.");

            Task.Run(async () => {

                await Task.Delay(1000);

                var currentPrice = _currencies[order.CurrencyPair].CurrentPrice;

                object obj = new object();

                if((order.Type == OrderType.Buy && order.Price >= currentPrice) || 
                (order.Type == OrderType.Sell && order.Price <= currentPrice))
                {
                    order.Status = OrderStatus.Executed;

                    lock (obj)
                    {
                        _orderHistory.Add(order);
                    }

                    OnOrderExecuted?.Invoke(order);
                    OnMarketData?.Invoke($"Ордер выполнен {order.Type} {order.Amount} {order.CurrencyPair}");
                }
                else
                {
                    order.Status = OrderStatus.Failed;
                    OnMarketData?.Invoke($"Ордер завершился с ошибкой: Цена сделал сильное проскальзывание {order.CurrencyPair}");
                }
            });

        }

        public Currency GetCurrencyInfo(string pair)
        {
            Currency cur;
            if (_currencies.TryGetValue(pair, out cur))
                return cur;

            return null;
        }

        public List<Currency> GetAllCurrencies()
        {
            return new List<Currency>(_currencies.Values);
        }

        public List<Order> GetOrderHistory()
        {
            return new List<Order>(_orderHistory);
        }
    }
}
