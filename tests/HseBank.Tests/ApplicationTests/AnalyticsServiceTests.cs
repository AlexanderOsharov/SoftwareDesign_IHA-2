using Moq;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.ApplicationTests;

public class AnalyticsServiceTests
{
    private readonly Mock<IAccountRepository> _mockAccountRepository;
    private readonly Mock<IOperationRepository> _mockOperationRepository;
    private readonly Mock<ICategoryRepository> _mockCategoryRepository;
    private readonly AnalyticsService _analyticsService;

    public AnalyticsServiceTests()
    {
        _mockAccountRepository = new Mock<IAccountRepository>();
        _mockOperationRepository = new Mock<IOperationRepository>();
        _mockCategoryRepository = new Mock<ICategoryRepository>();

        _analyticsService = new AnalyticsService(
            _mockAccountRepository.Object,
            _mockOperationRepository.Object,
            _mockCategoryRepository.Object);
    }

    [Fact]
    public async Task GetBalanceDifferenceForPeriodAsync_ValidData_ShouldCalculateCorrectly()
    {
        // Arrange
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);
        var operations = new List<Operation>
        {
            Operation.Create(OperationType.Income, Guid.NewGuid(), 1000m, new DateTime(2024, 1, 15)),
            Operation.Create(OperationType.Expense, Guid.NewGuid(), 300m, new DateTime(2024, 1, 20)),
            Operation.Create(OperationType.Income, Guid.NewGuid(), 500m, new DateTime(2024, 1, 25))
        };

        _mockOperationRepository
            .Setup(r => r.GetByDateRangeAsync(startDate, endDate))
            .ReturnsAsync(operations);

        // Act
        var difference = await _analyticsService.GetBalanceDifferenceForPeriodAsync(startDate, endDate);

        // Assert
        difference.Should().Be(1200m); // 1000 + 500 - 300 = 1200
    }

    [Fact]
    public async Task GetIncomeByCategoryAsync_ValidData_ShouldGroupCorrectly()
    {
        // Arrange
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);
        var salaryCategoryId = Guid.NewGuid();
        var bonusCategoryId = Guid.NewGuid();

        var operations = new List<Operation>
        {
            Operation.Create(OperationType.Income, Guid.NewGuid(), 1000m, new DateTime(2024, 1, 15), null, salaryCategoryId),
            Operation.Create(OperationType.Income, Guid.NewGuid(), 500m, new DateTime(2024, 1, 20), null, bonusCategoryId),
            Operation.Create(OperationType.Income, Guid.NewGuid(), 300m, new DateTime(2024, 1, 25), null, salaryCategoryId)
        };

        var categories = new List<Category>
        {
            Category.CreateWithId(salaryCategoryId, CategoryType.Income, "Salary"),
            Category.CreateWithId(bonusCategoryId, CategoryType.Income, "Bonus")
        };

        _mockOperationRepository
            .Setup(r => r.GetByDateRangeAsync(startDate, endDate))
            .ReturnsAsync(operations);

        _mockCategoryRepository
            .Setup(r => r.GetByIdAsync(salaryCategoryId))
            .ReturnsAsync(categories[0]);
        _mockCategoryRepository
            .Setup(r => r.GetByIdAsync(bonusCategoryId))
            .ReturnsAsync(categories[1]);

        // Act
        var result = await _analyticsService.GetIncomeByCategoryAsync(startDate, endDate);

        // Assert
        result.Should().HaveCount(2);
        result["Salary"].Should().Be(1300m); // 1000 + 300
        result["Bonus"].Should().Be(500m);
    }

    [Fact]
    public async Task GetAccountBalancesAsync_ValidData_ShouldReturnCorrectBalances()
    {
        // Arrange
        var accounts = new List<BankAccount>
        {
            BankAccount.CreateWithId(Guid.NewGuid(), "Account 1", 1000m),
            BankAccount.CreateWithId(Guid.NewGuid(), "Account 2", 2000m)
        };

        _mockAccountRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(accounts);

        // Act
        var balances = await _analyticsService.GetAccountBalancesAsync();

        // Assert
        balances.Should().HaveCount(2);
        balances[accounts[0].Id].Should().Be(1000m);
        balances[accounts[1].Id].Should().Be(2000m);
    }

    [Fact]
    public async Task RecalculateBalancesAsync_ValidData_ShouldRecalculateCorrectly()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Test Account", 500m);

        var operations = new List<Operation>
        {
            Operation.Create(OperationType.Income, accountId, 1000m, DateTime.Now.AddDays(-10)),
            Operation.Create(OperationType.Expense, accountId, 300m, DateTime.Now.AddDays(-5)),
            Operation.Create(OperationType.Income, accountId, 200m, DateTime.Now.AddDays(-1))
        };

        var accounts = new List<BankAccount> { account };

        _mockAccountRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(accounts);
        _mockOperationRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(operations);

        // Act
        await _analyticsService.RecalculateBalancesAsync();

        // Assert
        account.Balance.Should().Be(1400m); // 500 + 1000 - 300 + 200
        _mockAccountRepository.Verify(r => r.UpdateAsync(account), Times.Once);
        _mockAccountRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}