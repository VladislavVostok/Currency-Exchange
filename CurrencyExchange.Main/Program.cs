using CurrencyExchange.Core.Interfaces;
using CurrencyExchange.Main.Services;
using CurrencyExchange.Trading.Bots;
using CurrencyExchange.Trading.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using CurrencyExchange.Core.Services;
using CurrencyExchange.Core.Models;
using System.Collections.Concurrent;
using System;

class Program
{
	static void Main(string[] args)
	{


		//services.AddSingleton<IOrderRepository, OrderRepository>(); TODO Сделать
		//services.AddSingleton<ITradeLogger, ConsoleTradeLogger>();  TODO Сделать  


		//services.AddTransient<ConsoleInterface>();
		//services.AddSingleton<TradingApplication>();

		#region Настройка DI-контейнера
		var serviceProvider = new ServiceCollection()

			.AddSingleton<ICurrencyExchangeService, CurrencyExchangeService>()
			.AddSingleton<ConcurrentDictionary<string, Currency>>()
			.AddTransient<ITradingBot, SimpleArbitrageBot>()            // Регистрация бота
			.AddTransient<ITradingBot, TrendFollowingBot>()
			.AddSingleton<TradingApplication>()
			.AddTransient<ConsoleInterface>()
			.BuildServiceProvider();                                        // Создание сервис провайдера
		#endregion



		var exchange = serviceProvider.GetService<TradingApplication>();
		exchange.Run();


	}
}

public class TradingApplication
{
	private readonly ConsoleInterface _consoleInterface;
	private readonly ICurrencyExchangeService _exchange;
	private readonly IEnumerable<ITradingBot> _bots;
	private bool botActivate = false;

	public TradingApplication(ConsoleInterface consoleInterface,
							ICurrencyExchangeService exchange,
							IEnumerable<ITradingBot> bots)
	{
		_consoleInterface = consoleInterface;
		_exchange = exchange;
		_bots = bots;
	}

	public void Run()
	{
		_exchange.StartTrading();

		// Запуск всех ботов
		foreach (var bot in _bots)
		{
			bot.Start();
		}

		// Главный цикл меню
		while (true)
		{
			_consoleInterface.DisplayMenu();
			var choice = Console.ReadLine();

			switch (choice)
			{

				case "1":
					_consoleInterface.DisplayCurrencies(); break;
				case "2":
					_consoleInterface.PlaceBuyOrder(); break;
				case "3":
					_consoleInterface.PlaceSellOrder(); break;
				case "4":
					_consoleInterface.DisplayOrderHistory(); break;
				case "5":
					if (!botActivate)
					{
						foreach(var bot in _bots)
						{
							bot.Start();
						}
						botActivate = true;
						Console.WriteLine("Торговые боты активны!");
					}
					else
					{
						Console.WriteLine("Торговые боты уже активны!");
					}
					break;
				case "6":
					Console.WriteLine("Выход из программы");
					return;

				default:
					Console.WriteLine("Неверный выбор.");
					break;
			}
		}
	}
}