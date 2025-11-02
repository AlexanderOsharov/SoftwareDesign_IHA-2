using Moq;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.ApplicationTests;

public class FinanceFacadeTests
{
    private readonly Mock<IAccountRepository> _mockAccountRepository;
    private readonly Mock<ICategoryRepository> _mockCategoryRepository;
    private readonly Mock<IOperationRepository> _mockOperationRepository;
    private readonly Mock<IAnalyticsService> _mockAnalyticsService;
    private readonly DomainFactory _domainFactory;
    private readonly Mock<CommandInvoker> _mockCommandInvoker;
    private readonly FinanceFacade _financeFacade;

    public FinanceFacadeTests()
    {
        _mockAccountRepository = new Mock<IAccountRepository>();
        _mockCategoryRepository = new Mock<ICategoryRepository>();
        _mockOperationRepository = new Mock<IOperationRepository>();
        _mockAnalyticsService = new Mock<IAnalyticsService>();
        _domainFactory = new DomainFactory();
        _mockCommandInvoker = new Mock<CommandInvoker>();

        _financeFacade =
            new FinanceFacade(_mockAccountRepository.Object, _mockCategoryRepository.Object,
                              _mockOperationRepository.Object, _mockAnalyticsService.Object,
                              _domainFactory, _mockCommandInvoker.Object);
    }

    [Fact]
    public async Task CreateAccountAsync_ValidData_ShouldCreateAccount()
    {
        // Arrange
        var accountName = "Test Account";
        var initialBalance = 1000m;

        _mockAccountRepository.Setup(r => r.AddAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockAccountRepository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _financeFacade.CreateAccountAsync(accountName, initialBalance);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(accountName);
        result.Balance.Should().Be(initialBalance);
        _mockAccountRepository.Verify(r => r.AddAsync(It.IsAny<BankAccount>()), Times.Once);
        _mockAccountRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_ValidData_ShouldCreateCategory()
    {
        // Arrange
        var categoryType = CategoryType.Income;
        var categoryName = "Salary";

        _mockCategoryRepository.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Returns(Task.CompletedTask);
        _mockCategoryRepository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _financeFacade.CreateCategoryAsync(categoryType, categoryName);

        // Assert
        result.Should().NotBeNull();
        result.Type.Should().Be(categoryType);
        result.Name.Should().Be(categoryName);
        _mockCategoryRepository.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Once);
        _mockCategoryRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateOperationAsync_ValidIncome_ShouldCreateOperationAndUpdateBalance()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Test Account", 1000m);
        var operationType = OperationType.Income;
        var amount = 500m;
        var date = DateTime.Now;

        _mockAccountRepository.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);
        _mockAccountRepository.Setup(r => r.UpdateAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockOperationRepository.Setup(r => r.AddAsync(It.IsAny<Operation>()))
            .Returns(Task.CompletedTask);
        _mockAccountRepository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);
        _mockOperationRepository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _financeFacade.CreateOperationAsync(operationType, accountId, amount, date);

        // Assert
        result.Should().NotBeNull();
        account.Balance.Should().Be(1500m);  // 1000 + 500
        _mockAccountRepository.Verify(r => r.UpdateAsync(account), Times.Once);
        _mockOperationRepository.Verify(r => r.AddAsync(It.IsAny<Operation>()), Times.Once);
    }

    [Fact]
    public async Task CreateOperationAsync_InsufficientFunds_ShouldThrowException()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Test Account", 100m);
        var operationType = OperationType.Expense;
        var amount = 200m;

        _mockAccountRepository.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => _financeFacade.CreateOperationAsync(operationType, accountId, amount, DateTime.Now));
    }

    [Fact]
    public async Task GetAllAccountsAsync_ShouldReturnAllAccounts()
    {
        // Arrange
        var accounts = new List<BankAccount> { BankAccount.Create("Account 1", 1000m),
                                           BankAccount.Create("Account 2", 2000m) };

        _mockAccountRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(accounts);

        // Act
        var result = await _financeFacade.GetAllAccountsAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(accounts);
    }

    [Fact]
    public async Task GetAccountByIdAsync_ExistingAccount_ShouldReturnAccount()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var expectedAccount = BankAccount.CreateWithId(accountId, "Test Account", 1000m);

        _mockAccountRepository.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(expectedAccount);

        // Act
        var result = await _financeFacade.GetAccountByIdAsync(accountId);

        // Assert
        result.Should().Be(expectedAccount);
    }

    [Fact]
    public async Task GetAccountByIdAsync_NonExistentAccount_ShouldThrowException()
    {
        // Arrange
        var accountId = Guid.NewGuid();

        _mockAccountRepository
            .Setup(r => r.GetByIdAsync(accountId))
            .ReturnsAsync((BankAccount?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _financeFacade.GetAccountByIdAsync(accountId));
    }

    [Fact]
    public async Task TransferBetweenAccountsAsync_ValidTransfer_ShouldCompleteSuccessfully()
    {
        // Arrange
        var fromAccountId = Guid.NewGuid();
        var toAccountId = Guid.NewGuid();
        var fromAccount = BankAccount.CreateWithId(fromAccountId, "From", 1000m);
        var toAccount = BankAccount.CreateWithId(toAccountId, "To", 500m);
        var amount = 300m;

        _mockAccountRepository.Setup(r => r.GetByIdAsync(fromAccountId)).ReturnsAsync(fromAccount);
        _mockAccountRepository.Setup(r => r.GetByIdAsync(toAccountId)).ReturnsAsync(toAccount);
        _mockAccountRepository.Setup(r => r.UpdateAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockOperationRepository.Setup(r => r.AddAsync(It.IsAny<Operation>()))
            .Returns(Task.CompletedTask);

        // Act
        await _financeFacade.TransferBetweenAccountsAsync(fromAccountId, toAccountId, amount,
                                                          DateTime.Now);

        // Assert
        fromAccount.Balance.Should().Be(700m);
        toAccount.Balance.Should().Be(800m);
        _mockOperationRepository.Verify(r => r.AddAsync(It.IsAny<Operation>()), Times.Exactly(2));
    }
}
