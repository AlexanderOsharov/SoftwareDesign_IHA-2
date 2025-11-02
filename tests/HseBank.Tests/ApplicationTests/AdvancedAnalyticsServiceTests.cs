using Moq;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.ApplicationTests;

public class AdvancedAnalyticsServiceTests
{
    private readonly Mock<IAccountRepository> _mockAccountRepository;
    private readonly Mock<IOperationRepository> _mockOperationRepository;
    private readonly Mock<ICategoryRepository> _mockCategoryRepository;
    private readonly AdvancedAnalyticsService _advancedAnalyticsService;

    public AdvancedAnalyticsServiceTests()
    {
        _mockAccountRepository = new Mock<IAccountRepository>();
        _mockOperationRepository = new Mock<IOperationRepository>();
        _mockCategoryRepository = new Mock<ICategoryRepository>();

        _advancedAnalyticsService =
            new AdvancedAnalyticsService(_mockAccountRepository.Object, _mockOperationRepository.Object,
                                         _mockCategoryRepository.Object);
    }

    [Fact]
    public async Task GetFinancialHealthReportAsync_ValidData_ShouldCalculateCorrectMetrics()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var accounts =
            new List<BankAccount> { BankAccount.CreateWithId(accountId, "Main Account", 5000m) };

        var operations = new List<Operation> {
      Operation.Create(OperationType.Income, accountId, 10000m, DateTime.Now.AddDays(-30)),
      Operation.Create(OperationType.Expense, accountId, 7000m, DateTime.Now.AddDays(-15)),
      Operation.Create(OperationType.Income, accountId, 5000m, DateTime.Now.AddDays(-10)),
      Operation.Create(OperationType.Expense, accountId, 2000m, DateTime.Now.AddDays(-5))
    };

        _mockAccountRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(accounts);
        _mockOperationRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(operations);

        // Act
        var report = await _advancedAnalyticsService.GetFinancialHealthReportAsync();

        // Assert
        report.Should().NotBeNull();
        report.TotalIncome.Should().Be(15000m);
        report.TotalExpenses.Should().Be(9000m);
        report.NetWorth.Should().Be(5000m);
        report.SavingsRate.Should().BeApproximately(0.4, 0.01);  // (15000-9000)/15000 = 0.4

        // Исправленный расчет: 5000 / (9000/30) = 16.67
        report.EmergencyFundMonths.Should().BeApproximately(16.67, 0.01);

        report.FinancialHealthScore.Should().BeGreaterThan(0);
        report.Recommendations.Should().NotBeEmpty();
    }

    [Fact]
    public async Task DetectTransfersAsync_ShouldDetectLikelyTransfers()
    {
        // Arrange
        var account1 = Guid.NewGuid();
        var account2 = Guid.NewGuid();
        var transferDate = DateTime.Now;

        var operations = new List<Operation> {
      Operation.Create(OperationType.Expense, account1, 1000m, transferDate, "Transfer to savings"),
      Operation.Create(OperationType.Income, account2, 1000m, transferDate.AddHours(1),
                       "Transfer from main")
    };

        _mockOperationRepository
            .Setup(r => r.GetByDateRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync(operations);

        // Act
        var transfers = await _advancedAnalyticsService.DetectTransfersAsync(DateTime.Now.AddDays(-7),
                                                                             DateTime.Now);

        // Assert
        transfers.Should().HaveCount(1);
        transfers[0].Amount.Should().Be(1000m);
        transfers[0].Confidence.Should().BeGreaterThan(0.5);
    }

    [Fact]
    public async Task GetCategoryAnalysisAsync_ShouldGroupDataCorrectly()
    {
        // Arrange
        var foodCategoryId = Guid.NewGuid();
        var transportCategoryId = Guid.NewGuid();

        var operations =
            new List<Operation> { Operation.Create(OperationType.Expense, Guid.NewGuid(), 500m,
                                               DateTime.Now, "Lunch", foodCategoryId),
                              Operation.Create(OperationType.Expense, Guid.NewGuid(), 300m,
                                               DateTime.Now, "Bus", transportCategoryId),
                              Operation.Create(OperationType.Expense, Guid.NewGuid(), 200m,
                                               DateTime.Now, "Dinner", foodCategoryId) };

        var categories = new List<Category> {
      Category.CreateWithId(foodCategoryId, CategoryType.Expense, "Food"),
      Category.CreateWithId(transportCategoryId, CategoryType.Expense, "Transport")
    };

        _mockOperationRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(operations);
        _mockCategoryRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);

        // Act
        var analysis = await _advancedAnalyticsService.GetCategoryAnalysisAsync(
            DateTime.Now.AddDays(-30), DateTime.Now);

        // Assert
        analysis.Should().NotBeNull();
        analysis.CategoryStatistics.Should().HaveCount(2);

        var foodStat = analysis.CategoryStatistics.First(s => s.CategoryName == "Food");
        foodStat.TotalAmount.Should().Be(700m);
        foodStat.OperationCount.Should().Be(2);

        var transportStat = analysis.CategoryStatistics.First(s => s.CategoryName == "Transport");
        transportStat.TotalAmount.Should().Be(300m);
        transportStat.OperationCount.Should().Be(1);
    }

    [Fact]
    public void CreateAsciiBarChart_ValidData_ShouldGenerateChart()
    {
        // Arrange
        var data = new Dictionary<string, decimal>
        {
            ["Food"] = 500m,
            ["Transport"] = 300m,
            ["Entertainment"] = 200m
        };

        // Act
        var chart = _advancedAnalyticsService.CreateAsciiBarChart(data, 40);

        // Assert
        chart.Should().NotBeNullOrEmpty();
        chart.Should().Contain("Food");
        chart.Should().Contain("Transport");
        chart.Should().Contain("Entertainment");
        chart.Should().Contain("█");  // Bar characters
    }

    [Fact]
    public void CreateAsciiBarChart_EmptyData_ShouldReturnMessage()
    {
        // Arrange
        var emptyData = new Dictionary<string, decimal>();

        // Act
        var chart = _advancedAnalyticsService.CreateAsciiBarChart(emptyData);

        // Assert
        chart.Should().Be("Нет данных для отображения");
    }

    [Fact]
    public void CalculateHealthScore_GoodMetrics_ShouldReturnHighScore()
    {
        // Access private method via reflection for testing
        var method =
            typeof(AdvancedAnalyticsService)
                .GetMethod("CalculateHealthScore", System.Reflection.BindingFlags.NonPublic |
                                                       System.Reflection.BindingFlags.Instance);

        // Act
        var score = (double)method!.Invoke(_advancedAnalyticsService, new object[] { 0.25, 6.0 })!;

        // Assert
        score.Should().Be(100.0);  // 40 (savings) + 60 (emergency fund) = 100
    }

    [Fact]
    public void CalculateHealthScore_PoorMetrics_ShouldReturnLowScore()
    {
        // Access private method via reflection for testing
        var method =
            typeof(AdvancedAnalyticsService)
                .GetMethod("CalculateHealthScore", System.Reflection.BindingFlags.NonPublic |
                                                       System.Reflection.BindingFlags.Instance);

        // Act
        var score = (double)method!.Invoke(_advancedAnalyticsService, new object[] { 0.05, 0.5 })!;

        // Assert
        // 10 (savings) + 0 (emergency fund < 1 month) = 10
        score.Should().Be(10.0);
    }
}
