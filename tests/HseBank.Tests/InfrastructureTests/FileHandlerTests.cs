using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using HseBank.Infrastructure.FileHandlers;
using Xunit;

namespace HseBank.Tests.InfrastructureTests;

public class FileHandlerTests : IDisposable
{
    private readonly JsonFileHandler _jsonHandler;
    private readonly CsvFileHandler _csvHandler;
    private readonly string _testDirectory;

    public FileHandlerTests()
    {
        _jsonHandler = new JsonFileHandler();
        _csvHandler = new CsvFileHandler();
        _testDirectory = Path.Combine(Path.GetTempPath(), "HseBankTests");

        // Создаем тестовую директорию
        Directory.CreateDirectory(_testDirectory);
    }

    [Fact]
    public async Task JsonFileHandler_WithSimpleData_ShouldWorkCorrectly()
    {
        // Arrange
        var testData = new { Message = "Hello", Number = 42 };
        var filePath = Path.Combine(_testDirectory, "simple_test.json");

        // Act
        await _jsonHandler.WriteAsync(filePath, testData);
        var readData = await _jsonHandler.ReadAsync<object>(filePath);

        // Assert
        readData.Should().NotBeNull();
    }

    [Fact]
    public async Task JsonFileHandler_WithListData_ShouldWorkCorrectly()
    {
        // Arrange
        var testData =
            new List<object> { new { Id = 1, Name = "Item1" }, new { Id = 2, Name = "Item2" } };

        var filePath = Path.Combine(_testDirectory, "list_test.json");

        // Act
        await _jsonHandler.WriteAsync(filePath, testData);
        var readData = await _jsonHandler.ReadAsync<List<object>>(filePath);

        // Assert
        readData.Should().NotBeNull();
        readData.Should().HaveCount(2);
    }

    [Fact]
    public async Task CsvFileHandler_WithSimpleList_ShouldWorkCorrectly()
    {
        // Arrange
        var testData = new List<object> { new { Column1 = "Value1", Column2 = 100 },
                                      new { Column1 = "Value2", Column2 = 200 } };

        var filePath = Path.Combine(_testDirectory, "csv_test.csv");

        // Act
        await _csvHandler.WriteAsync(filePath, testData);

        // Для CSV мы можем только проверить что файл создался и не пустой
        var fileExists = File.Exists(filePath);
        var fileContent = await File.ReadAllTextAsync(filePath);

        // Assert
        fileExists.Should().BeTrue();
        fileContent.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task FileHandlers_WithNonExistentFile_ShouldThrowFileNotFoundException()
    {
        // Arrange
        var nonExistentPath = Path.Combine(_testDirectory, "nonexistent.json");

        // Act & Assert
        await Assert.ThrowsAsync<FileNotFoundException>(
            () => _jsonHandler.ReadAsync<object>(nonExistentPath));
    }

    [Fact]
    public async Task JsonFileHandler_WithComplexObject_ShouldWorkCorrectly()
    {
        // Arrange
        var complexData =
            new
            {
                Accounts = new[] { new { Id = Guid.NewGuid(), Name = "Account1", Balance = 1000m },
                                 new { Id = Guid.NewGuid(), Name = "Account2", Balance = 2000m } },
                Total = 3000m
            };

        var filePath = Path.Combine(_testDirectory, "complex_test.json");

        // Act
        await _jsonHandler.WriteAsync(filePath, complexData);
        var readData = await _jsonHandler.ReadAsync<object>(filePath);

        // Assert
        readData.Should().NotBeNull();
    }

    [Fact]
    public async Task CsvFileHandler_Write_ShouldCreateFile()
    {
        // Arrange
        // Используем объект с свойствами вместо строки
        var testData = new { Data = "Simple string data" };
        var filePath = Path.Combine(_testDirectory, "object_test.csv");

        // Act
        await _csvHandler.WriteAsync(filePath, testData);
        var fileExists = File.Exists(filePath);

        // Assert
        fileExists.Should().BeTrue();
    }

    [Fact]
    public async Task JsonFileHandler_WithEmptyObject_ShouldWorkCorrectly()
    {
        // Arrange
        var emptyData = new { };
        var filePath = Path.Combine(_testDirectory, "empty_test.json");

        // Act
        await _jsonHandler.WriteAsync(filePath, emptyData);
        var readData = await _jsonHandler.ReadAsync<object>(filePath);

        // Assert
        readData.Should().NotBeNull();
    }

    [Fact]
    public async Task FileHandlers_WithSpecialCharacters_ShouldWorkCorrectly()
    {
        // Arrange
        var testData = new { Message = "Тест с русскими символами и emoji 🚀", Number = 123.45m };

        var jsonFilePath = Path.Combine(_testDirectory, "unicode_test.json");
        var csvFilePath = Path.Combine(_testDirectory, "unicode_test.csv");

        // Act & Assert для JSON
        await _jsonHandler.WriteAsync(jsonFilePath, testData);
        var jsonReadData = await _jsonHandler.ReadAsync<object>(jsonFilePath);
        jsonReadData.Should().NotBeNull();

        // Act & Assert для CSV
        await _csvHandler.WriteAsync(csvFilePath, new List<object> { testData });
        var csvFileExists = File.Exists(csvFilePath);
        csvFileExists.Should().BeTrue();
    }

    [Fact]
    public async Task CsvFileHandler_WithSingleObject_ShouldWorkCorrectly()
    {
        // Arrange
        var testData = new { Name = "Test", Value = 42 };
        var filePath = Path.Combine(_testDirectory, "single_object_test.csv");

        // Act
        await _csvHandler.WriteAsync(filePath, testData);
        var fileExists = File.Exists(filePath);
        var fileContent = await File.ReadAllTextAsync(filePath);

        // Assert
        fileExists.Should().BeTrue();
        fileContent.Should().NotBeNullOrEmpty();
    }

    // Очистка после тестов
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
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

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
