using System;
using HseBank.Application.Patterns.Command;
using HseBank.Application.Patterns.Factory;
using HseBank.Application.Patterns.Facade;
using HseBank.Application.Patterns.Proxy;
using HseBank.Application.Patterns.TemplateMethod;
using HseBank.Application.Services;
using HseBank.Core.Interfaces;
using HseBank.Infrastructure.FileHandlers;
using HseBank.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace HseBank.Application.DI;

/// <summary>
/// Расширения для регистрации сервисов в DI-контейнере.
/// </summary>
public static class ServiceCollectionExtensions {
  /// <summary>
  /// Регистрирует все необходимые сервисы приложения.
  /// </summary>
  /// <param name="services">Коллекция сервисов для регистрации.</param>
  /// <returns>Обновленная коллекция сервисов.</returns>
  public static IServiceCollection AddApplicationServices(this IServiceCollection services) {
    // Базовые репозитории
    services.AddScoped<InMemoryRepository<Core.Entities.BankAccount>>();
    services.AddScoped<InMemoryRepository<Core.Entities.Category>>();
    services.AddScoped<InMemoryRepository<Core.Entities.Operation>>();

    // Прокси-репозитории с кэшированием
    services.AddScoped<IRepository<Core.Entities.BankAccount>>(
        provider => new CachedRepositoryProxy<Core.Entities.BankAccount>(
            provider.GetRequiredService<InMemoryRepository<Core.Entities.BankAccount>>()));

    services.AddScoped<IRepository<Core.Entities.Category>>(
        provider => new CachedRepositoryProxy<Core.Entities.Category>(
            provider.GetRequiredService<InMemoryRepository<Core.Entities.Category>>()));

    services.AddScoped<IRepository<Core.Entities.Operation>>(
        provider => new CachedRepositoryProxy<Core.Entities.Operation>(
            provider.GetRequiredService<InMemoryRepository<Core.Entities.Operation>>()));

    // Конкретные репозитории
    services.AddScoped<IAccountRepository, AccountRepository>();
    services.AddScoped<ICategoryRepository, CategoryRepository>();
    services.AddScoped<IOperationRepository, OperationRepository>();

    // Паттерны
    services.AddSingleton<DomainFactory>();
    services.AddSingleton<CommandInvoker>();

    // Сервисы
    services.AddScoped<IAnalyticsService, AnalyticsService>();
    services.AddScoped<BalanceRecalculationService>();
    services.AddScoped<FileImportExportService>();

    // Импортеры (Шаблонный метод)
    services.AddScoped<JsonImporter>();
    services.AddScoped<CsvImporter>();
    services.AddScoped<YamlImporter>();

    // Обработчики файлов
    services.AddSingleton<IFileHandler, JsonFileHandler>();
    services.AddSingleton<IFileHandler, CsvFileHandler>();
    services.AddSingleton<IFileHandler, YamlFileHandler>();

    // Фасад
    services.AddScoped<FinanceFacade>();

    // Команды
    services.AddTransient<CreateAccountCommand>();
    services.AddTransient<CreateCategoryCommand>();
    services.AddTransient<CreateOperationCommand>();
    services.AddTransient<DeleteAccountCommand>();
    services.AddTransient<DeleteCategoryCommand>();
    services.AddTransient<DeleteOperationCommand>();

    // Аналитика
    services.AddScoped<AdvancedAnalyticsService>();
    services.AddTransient<TransferBetweenAccountsCommand>();

    return services;
  }
}
