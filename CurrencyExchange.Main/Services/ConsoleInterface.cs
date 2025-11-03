using CurrencyExchange.Core.Interfaces;
using CurrencyExchange.Core.Models;
using CurrencyExchange.Trading.Interfaces;

namespace CurrencyExchange.Main.Services
{
    public class ConsoleInterface
    {
        private readonly ICurrencyExchangeService _exchange;
        private readonly List<ITradingBot> _bots;


        public ConsoleInterface(ICurrencyExchangeService exchange, IEnumerable<ITradingBot> bots)
        {
            _exchange = exchange;
            _bots = bots.ToList();

            // Подписка на события
            _exchange.OnPriceUpdate += DisplayPriceUpdate;
            _exchange.OnOrderExecuted += DisplayOrderExecuted;
            _exchange.OnMarketData += DisplayMessages;

		}

        // Методы отображения как в предыдущем примере...
        public void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ВАЛЮТНАЯ БИРЖА ===");
            Console.WriteLine("1. Показать курсы валют");
            Console.WriteLine("2. Разместить ордер на покупку");
            Console.WriteLine("3. Разместить ордер на продажу");
            Console.WriteLine("4. История ордеров");
            Console.WriteLine("5. Запустить торгового бота");
            Console.WriteLine("6. Выход");
            Console.Write("Выберите опцию: ");
        }
        public void DisplayCurrencies()
        {
            Console.WriteLine("\n--- ТЕКУЩИЕ КУРСЫ ---");
            var currencies = _exchange.GetAllCurrencies();
            foreach (var currency in currencies)
            {
                Console.WriteLine($"{currency.Code} ({currency.Name}): {currency.CurrentPrice}");
            }
            Console.WriteLine();
        }
        private void DisplayPriceUpdate(string currencyPair, decimal newPrice)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{currencyPair}: {newPrice}");
            Console.ResetColor();
        }
		private void DisplayMessages(string message)
		{
			Console.ForegroundColor = ConsoleColor.Magenta;
			Console.WriteLine($"{message}");
			Console.ResetColor();
		}

		private void DisplayOrderExecuted(Order order)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"ORDER EXECUTED: {order.Type} {order.Amount} {order.CurrencyPair} at {order.Price}");
            Console.ResetColor();
        }

        public void PlaceBuyOrder()
        {
            Console.Write("Валютная пара (например, USD/EUR): ");
            var pair = Console.ReadLine();

            Console.Write("Количество: ");
            var amount = decimal.Parse(Console.ReadLine());

            Console.Write("Цена: ");
            var price = decimal.Parse(Console.ReadLine());

            var order = new Order
            {
                CurrencyPair = pair,
                Type = OrderType.Buy,
                Amount = amount,
                Price = price
            };

            _exchange.PlaceOrder(order);
            Console.WriteLine("Ордер на покупку размещен!");
        }

        public void PlaceSellOrder()
        {
            Console.Write("Валютная пара (например, USD/EUR): ");
            var pair = Console.ReadLine();

            Console.Write("Количество: ");
            var amount = decimal.Parse(Console.ReadLine());

            Console.Write("Цена: ");
            var price = decimal.Parse(Console.ReadLine());

            var order = new Order
            {
                CurrencyPair = pair,
                Type = OrderType.Sell,
                Amount = amount,
                Price = price
            };

            _exchange.PlaceOrder(order);
            Console.WriteLine("Ордер на продажу размещен!");
        }

        public void DisplayOrderHistory()
        {
            var history = _exchange.GetOrderHistory();
            Console.WriteLine("\n--- ИСТОРИЯ ОРДЕРОВ ---");

            if (history.Count == 0)
            {
                Console.WriteLine("Ордеров нет");
                return;
            }

            foreach (var order in history)
            {
                Console.WriteLine($"{order.CreatedAt:T} - {order.Type} {order.Amount} {order.CurrencyPair} " +
                                $"at {order.Price} - {order.Status}");
            }
            Console.WriteLine();
        }

    }
}