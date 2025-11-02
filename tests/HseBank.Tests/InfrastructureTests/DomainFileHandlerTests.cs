using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using HseBank.Infrastructure.FileHandlers;
using Xunit;

namespace HseBank.Tests.InfrastructureTests;

public class DomainFileHandlerTests : IDisposable
{
    private readonly JsonFileHandler _jsonHandler;
    private readonly string _testDirectory;

    public DomainFileHandlerTests()
    {
        _jsonHandler = new JsonFileHandler();
        _testDirectory = Path.Combine(Path.GetTempPath(), "HseBankDomainTests");
        Directory.CreateDirectory(_testDirectory);
    }

    [Fact]
    public async Task JsonFileHandler_WithDomainLikeData_ShouldWorkCorrectly()
    {
        // Arrange
        var domainData =
            new
            {
                Accounts = new[] { new { Id = Guid.NewGuid(), Name = "Main Account", Balance = 1000m,
                                       InitialBalance = 1000m },
                                 new { Id = Guid.NewGuid(), Name = "Savings", Balance = 5000m,
                                       InitialBalance = 5000m } },
                Categories = new[] { new { Id = Guid.NewGuid(), Type = "Income", Name = "Salary" },
                                   new { Id = Guid.NewGuid(), Type = "Expense", Name = "Food" } },
                Operations = new[] { new { Id = Guid.NewGuid(), Type = "Income",
                                         BankAccountId = Guid.NewGuid(), Amount = 1000m,
                                         Date = DateTime.Now, Description = "Test operation" } }
            };

        var filePath = Path.Combine(_testDirectory, "domain_data_test.json");

        // Act
        await _jsonHandler.WriteAsync(filePath, domainData);
        var readData = await _jsonHandler.ReadAsync<object>(filePath);

        // Assert
        readData.Should().NotBeNull();

        // Проверяем что файл создался и содержит данные
        var fileInfo = new FileInfo(filePath);
        fileInfo.Exists.Should().BeTrue();
        fileInfo.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task JsonFileHandler_WithImportExportData_ShouldWorkCorrectly()
    {
        // Arrange
        var importData = new
        {
            Accounts = new List<object> { new { Id = Guid.NewGuid(), Name = "Account1",
                                          InitialBalance = 1000m, Balance = 1500m },
                                    new { Id = Guid.NewGuid(), Name = "Account2",
                                          InitialBalance = 2000m, Balance = 2500m } },
            Categories =
              new List<object> { new { Id = Guid.NewGuid(), Type = 0, Name = "IncomeCategory" },
                             new { Id = Guid.NewGuid(), Type = 1, Name = "ExpenseCategory" } },
            Operations =
              new List<object> { new { Id = Guid.NewGuid(), Type = 0, BankAccountId = Guid.NewGuid(),
                                   Amount = 500m, Date = DateTime.Now.AddDays(-1),
                                   Description = "Test income", CategoryId = Guid.NewGuid() } }
        };

        var filePath = Path.Combine(_testDirectory, "import_export_test.json");

        // Act
        await _jsonHandler.WriteAsync(filePath, importData);
        var readData = await _jsonHandler.ReadAsync<object>(filePath);

        // Assert
        readData.Should().NotBeNull();
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }
        catch
        {
            // Игнорируем ошибки очистки
        }
    }
}
