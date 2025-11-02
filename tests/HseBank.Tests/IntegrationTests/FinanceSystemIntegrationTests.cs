using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.IntegrationTests;

public class FinanceSystemIntegrationTests
{
    [Fact]
    public async Task CompleteWorkflow_ShouldWorkCorrectly()
    {
        // Arrange - Create real repositories (in-memory)
        var accountRepository = new AccountRepository();
        var categoryRepository = new CategoryRepository();
        var operationRepository = new OperationRepository();

        var domainFactory = new DomainFactory();
        var analyticsService =
            new AnalyticsService(accountRepository, operationRepository, categoryRepository);

        // Act - Complete workflow
        // 1. Create accounts
        var mainAccount = domainFactory.CreateBankAccount("Main Account", 5000m);
        var savingsAccount = domainFactory.CreateBankAccount("Savings Account", 1000m);

        await accountRepository.AddAsync(mainAccount);
        await accountRepository.AddAsync(savingsAccount);
        await accountRepository.SaveChangesAsync();

        // 2. Create categories
        var salaryCategory = domainFactory.CreateCategory(CategoryType.Income, "Salary");
        var foodCategory = domainFactory.CreateCategory(CategoryType.Expense, "Food");

        await categoryRepository.AddAsync(salaryCategory);
        await categoryRepository.AddAsync(foodCategory);
        await categoryRepository.SaveChangesAsync();

        // 3. Create operations
        var salaryOperation = domainFactory.CreateOperation(OperationType.Income, mainAccount.Id,
                                                            10000m, DateTime.Now.AddDays(-30),
                                                            "Monthly salary", salaryCategory.Id);

        var foodOperation =
            domainFactory.CreateOperation(OperationType.Expense, mainAccount.Id, 2000m,
                                          DateTime.Now.AddDays(-15), "Groceries", foodCategory.Id);

        await operationRepository.AddAsync(salaryOperation);
        await operationRepository.AddAsync(foodOperation);

        // Update account balances
        mainAccount.AddToBalance(10000m);
        mainAccount.SubtractFromBalance(2000m);

        await accountRepository.UpdateAsync(mainAccount);
        await operationRepository.SaveChangesAsync();
        await accountRepository.SaveChangesAsync();

        // 4. Perform analytics
        var balanceDifference = await analyticsService.GetBalanceDifferenceForPeriodAsync(
            DateTime.Now.AddDays(-60), DateTime.Now);

        var accountBalances = await analyticsService.GetAccountBalancesAsync();

        // Assert
        mainAccount.Balance.Should().Be(13000m);  // 5000 + 10000 - 2000
        balanceDifference.Should().Be(8000m);     // 10000 - 2000
        accountBalances[mainAccount.Id].Should().Be(13000m);
        accountBalances[savingsAccount.Id].Should().Be(1000m);
    }

    [Fact]
    public async Task TransferBetweenAccounts_Integration_ShouldWorkCorrectly()
    {
        // Arrange
        var accountRepository = new AccountRepository();
        var operationRepository = new OperationRepository();
        var domainFactory = new DomainFactory();

        var account1 = domainFactory.CreateBankAccount("Account 1", 5000m);
        var account2 = domainFactory.CreateBankAccount("Account 2", 1000m);

        await accountRepository.AddAsync(account1);
        await accountRepository.AddAsync(account2);
        await accountRepository.SaveChangesAsync();

        var transferCommand = new TransferBetweenAccountsCommand(
            accountRepository, operationRepository, domainFactory, account1.Id, account2.Id, 1500m,
            DateTime.Now, "Test transfer");

        // Act
        await transferCommand.ExecuteAsync();

        // Assert
        var updatedAccount1 = await accountRepository.GetByIdAsync(account1.Id);
        var updatedAccount2 = await accountRepository.GetByIdAsync(account2.Id);

        updatedAccount1!.Balance.Should().Be(3500m);  // 5000 - 1500
        updatedAccount2!.Balance.Should().Be(2500m);  // 1000 + 1500

        // Verify operations were created
        var account1Operations = await operationRepository.GetByAccountAsync(account1.Id);
        var account2Operations = await operationRepository.GetByAccountAsync(account2.Id);

        account1Operations.Should().HaveCount(1);
        account2Operations.Should().HaveCount(1);

        account1Operations.First().Type.Should().Be(OperationType.Expense);
        account2Operations.First().Type.Should().Be(OperationType.Income);
    }
}
