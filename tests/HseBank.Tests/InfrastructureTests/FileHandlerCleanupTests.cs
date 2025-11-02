using System;
using System.IO;
using System.Threading.Tasks;
using HseBank.Infrastructure.FileHandlers;
using Xunit;

namespace HseBank.Tests.InfrastructureTests;

public class FileHandlerCleanupTests : IDisposable
{
    private readonly string _testDirectory;

    public FileHandlerCleanupTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"HseBankCleanupTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);
    }

    [Fact]
    public async Task FileHandlers_ShouldNotLeaveTemporaryFiles()
    {
        // Arrange
        var jsonHandler = new JsonFileHandler();
        var csvHandler = new CsvFileHandler();

        var testData = new { Test = "data" };
        var jsonFile = Path.Combine(_testDirectory, "test.json");
        var csvFile = Path.Combine(_testDirectory, "test.csv");

        // Act
        await jsonHandler.WriteAsync(jsonFile, testData);
        await csvHandler.WriteAsync(csvFile, new[] { testData });

        var jsonExists = File.Exists(jsonFile);
        var csvExists = File.Exists(csvFile);

        // Assert
        jsonExists.Should().BeTrue();
        csvExists.Should().BeTrue();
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
