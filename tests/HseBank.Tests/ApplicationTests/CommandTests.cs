using Moq;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.ApplicationTests;

public class CommandTests
{
    private readonly Mock<IAccountRepository> _mockAccountRepository;
    private readonly Mock<ICategoryRepository> _mockCategoryRepository;
    private readonly Mock<IOperationRepository> _mockOperationRepository;
    private readonly DomainFactory _domainFactory;

    public CommandTests()
    {
        _mockAccountRepository = new Mock<IAccountRepository>();
        _mockCategoryRepository = new Mock<ICategoryRepository>();
        _mockOperationRepository = new Mock<IOperationRepository>();
        _domainFactory = new DomainFactory();
    }

    [Fact]
    public async Task CreateAccountCommand_Execute_ShouldCreateAccount()
    {
        // Arrange
        var command = new CreateAccountCommand(_mockAccountRepository.Object, _domainFactory,
                                               "Test Account", 1000m);

        _mockAccountRepository.Setup(r => r.AddAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockAccountRepository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        await command.ExecuteAsync();

        // Assert
        _mockAccountRepository.Verify(r => r.AddAsync(It.IsAny<BankAccount>()), Times.Once);
        _mockAccountRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAccountCommand_Undo_ShouldDeleteAccount()
    {
        // Arrange
        var command = new CreateAccountCommand(_mockAccountRepository.Object, _domainFactory,
                                               "Test Account", 1000m);

        // First execute to create the account
        _mockAccountRepository.Setup(r => r.AddAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockAccountRepository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        await command.ExecuteAsync();

        // Setup for undo
        _mockAccountRepository.Setup(r => r.DeleteAsync(It.IsAny<Guid>())).Returns(Task.CompletedTask);

        // Act
        await command.UndoAsync();

        // Assert
        _mockAccountRepository.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task CreateOperationCommand_Execute_ShouldCreateOperationAndUpdateBalance()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Test Account", 1000m);

        var command = new CreateOperationCommand(
            _mockOperationRepository.Object, _mockAccountRepository.Object, _domainFactory,
            OperationType.Income, accountId, 500m, DateTime.Now, "Test Operation");

        _mockAccountRepository.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);
        _mockAccountRepository.Setup(r => r.UpdateAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockOperationRepository.Setup(r => r.AddAsync(It.IsAny<Operation>()))
            .Returns(Task.CompletedTask);

        // Act
        await command.ExecuteAsync();

        // Assert
        account.Balance.Should().Be(1500m);  // 1000 + 500
        _mockAccountRepository.Verify(r => r.UpdateAsync(account), Times.Once);
        _mockOperationRepository.Verify(r => r.AddAsync(It.IsAny<Operation>()), Times.Once);
    }

    [Fact]
    public async Task CreateOperationCommand_InsufficientFunds_ShouldThrowException()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Test Account", 100m);

        var command =
            new CreateOperationCommand(_mockOperationRepository.Object, _mockAccountRepository.Object,
                                       _domainFactory, OperationType.Expense, accountId,
                                       200m,  // More than balance
                                       DateTime.Now);

        _mockAccountRepository.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(() => command.ExecuteAsync());
    }

    [Fact]
    public async Task TransferBetweenAccountsCommand_Execute_ShouldTransferFunds()
    {
        // Arrange
        var fromAccountId = Guid.NewGuid();
        var toAccountId = Guid.NewGuid();
        var fromAccount = BankAccount.CreateWithId(fromAccountId, "From Account", 1000m);
        var toAccount = BankAccount.CreateWithId(toAccountId, "To Account", 500m);

        var command = new TransferBetweenAccountsCommand(
            _mockAccountRepository.Object, _mockOperationRepository.Object, _domainFactory,
            fromAccountId, toAccountId, 300m, DateTime.Now, "Test Transfer");

        _mockAccountRepository.Setup(r => r.GetByIdAsync(fromAccountId)).ReturnsAsync(fromAccount);
        _mockAccountRepository.Setup(r => r.GetByIdAsync(toAccountId)).ReturnsAsync(toAccount);
        _mockAccountRepository.Setup(r => r.UpdateAsync(It.IsAny<BankAccount>()))
            .Returns(Task.CompletedTask);
        _mockOperationRepository.Setup(r => r.AddAsync(It.IsAny<Operation>()))
            .Returns(Task.CompletedTask);

        // Act
        await command.ExecuteAsync();

        // Assert
        fromAccount.Balance.Should().Be(700m);  // 1000 - 300
        toAccount.Balance.Should().Be(800m);    // 500 + 300
        _mockOperationRepository.Verify(r => r.AddAsync(It.IsAny<Operation>()), Times.Exactly(2));
    }

    [Fact]
    public async Task CommandInvoker_ExecuteAndUndo_ShouldWorkCorrectly()
    {
        // Arrange
        var invoker = new CommandInvoker();
        var mockCommand = new Mock<ICommand>();

        mockCommand.Setup(c => c.ExecuteAsync()).Returns(Task.CompletedTask);
        mockCommand.Setup(c => c.UndoAsync()).Returns(Task.CompletedTask);

        // Act & Assert
        invoker.RegisterCommand("test", mockCommand.Object);
        await invoker.ExecuteCommandAsync("test");
        await invoker.UndoLastCommandAsync();

        // Verify
        mockCommand.Verify(c => c.ExecuteAsync(), Times.Once);
        mockCommand.Verify(c => c.UndoAsync(), Times.Once);
    }
}
