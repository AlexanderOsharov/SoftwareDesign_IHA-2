using System;
using System.Threading.Tasks;
using HseBank.Application.DI;
using HseBank.Application.Services;
using HseBank.ConsoleApp.Menu;
using Microsoft.Extensions.DependencyInjection;

namespace HseBank.ConsoleApp;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            var serviceProvider = ConfigureServices();
            var menuSystem = serviceProvider.GetRequiredService<MenuSystem>();

            await menuSystem.RunAsync();
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteLineWithColor($"Критическая ошибка: {ex.Message}", ConsoleColor.Red);
            ConsoleHelper.WriteLineWithColor(ex.StackTrace ?? "Стек трейс недоступен",
                                             ConsoleColor.DarkRed);
            ConsoleHelper.ShowPressAnyKeyToContinue();
        }
    }

    static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddApplicationServices();

        services.AddScoped<MenuSystem>();
        services.AddScoped<FileImportExportService>();

        return services.BuildServiceProvider();
    }
}
