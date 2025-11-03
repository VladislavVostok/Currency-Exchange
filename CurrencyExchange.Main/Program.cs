using CurrencyExchange.Core.Interfaces;
using CurrencyExchange.Main.Services;
using CurrencyExchange.Trading.Bots;
using CurrencyExchange.Trading.Interfaces;

class Program
{
    static void Main(string[] args)
    {

        //services.AddSingleton<ICurrencyExchange, CurrencyExchange>();
        //services.AddSingleton<IOrderRepository, OrderRepository>();
        //services.AddSingleton<ITradeLogger, ConsoleTradeLogger>();

        //// Регистрация ботов
        //services.AddTransient<ITradingBot, SimpleArbitrageBot>();
        //services.AddTransient<ITradingBot, TrendFollowingBot>();

        //services.AddTransient<ConsoleInterface>();
        //services.AddSingleton<TradingApplication>();
    }
}

public class TradingApplication
{
    private readonly ConsoleInterface _consoleInterface;
    private readonly ICurrencyExchangeService _exchange;
    private readonly IEnumerable<ITradingBot> _bots;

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
            // Обработка пользовательского ввода...
        }
    }
}