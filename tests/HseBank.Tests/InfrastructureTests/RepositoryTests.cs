using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.InfrastructureTests;

public class RepositoryTests
{
    [Fact]
    public async Task InMemoryRepository_AddAndGet_ShouldWorkCorrectly()
    {
        // Arrange
        var repository = new InMemoryRepository<BankAccount>(a => a.Id);
        var account = BankAccount.Create("Test Account", 1000m);

        // Act
        await repository.AddAsync(account);
        var retrieved = await repository.GetByIdAsync(account.Id);

        // Assert
        retrieved.Should().NotBeNull();
        retrieved!.Id.Should().Be(account.Id);
        retrieved.Name.Should().Be(account.Name);
    }

    [Fact]
    public async Task InMemoryRepository_GetAll_ShouldReturnAllEntities()
    {
        // Arrange
        var repository = new InMemoryRepository<BankAccount>(a => a.Id);
        var account1 = BankAccount.Create("Account 1", 1000m);
        var account2 = BankAccount.Create("Account 2", 2000m);

        // Act
        await repository.AddAsync(account1);
        await repository.AddAsync(account2);
        var allAccounts = await repository.GetAllAsync();

        // Assert
        allAccounts.Should().HaveCount(2);
        allAccounts.Should().Contain(a => a.Name == "Account 1");
        allAccounts.Should().Contain(a => a.Name == "Account 2");
    }

    [Fact]
    public async Task InMemoryRepository_Update_ShouldUpdateEntity()
    {
        // Arrange
        var repository = new InMemoryRepository<BankAccount>(a => a.Id);
        var account = BankAccount.Create("Old Name", 1000m);
        await repository.AddAsync(account);

        // Act
        account.UpdateName("New Name");
        await repository.UpdateAsync(account);
        var updated = await repository.GetByIdAsync(account.Id);

        // Assert
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("New Name");
    }

    [Fact]
    public async Task InMemoryRepository_Delete_ShouldRemoveEntity()
    {
        // Arrange
        var repository = new InMemoryRepository<BankAccount>(a => a.Id);
        var account = BankAccount.Create("Test Account", 1000m);
        await repository.AddAsync(account);

        // Act
        await repository.DeleteAsync(account.Id);
        var deleted = await repository.GetByIdAsync(account.Id);

        // Assert
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task InMemoryRepository_Find_ShouldReturnMatchingEntities()
    {
        // Arrange
        var repository = new InMemoryRepository<BankAccount>(a => a.Id);
        var account1 = BankAccount.Create("Salary Account", 1000m);
        var account2 = BankAccount.Create("Savings Account", 2000m);
        await repository.AddAsync(account1);
        await repository.AddAsync(account2);

        // Act
        var salaryAccounts = await repository.FindAsync(a => a.Name.Contains("Salary"));

        // Assert
        salaryAccounts.Should().HaveCount(1);
        salaryAccounts.First().Name.Should().Be("Salary Account");
    }

    [Fact]
    public async Task AccountRepository_GetByName_ShouldReturnCorrectAccount()
    {
        // Arrange
        var repository = new AccountRepository();
        var account = BankAccount.Create("Specific Name", 1000m);
        await repository.AddAsync(account);

        // Act
        var found = await repository.GetByNameAsync("Specific Name");

        // Assert
        found.Should().NotBeNull();
        found!.Name.Should().Be("Specific Name");
    }

    [Fact]
    public async Task AccountRepository_GetByName_NonExistent_ShouldReturnNull()
    {
        // Arrange
        var repository = new AccountRepository();

        // Act
        var found = await repository.GetByNameAsync("Non Existent");

        // Assert
        found.Should().BeNull();
    }

    [Fact]
    public async Task AccountRepository_GetAccountsWithBalanceGreaterThan_ShouldFilterCorrectly()
    {
        // Arrange
        var repository = new AccountRepository();
        var account1 = BankAccount.Create("Account 1", 1000m);
        var account2 = BankAccount.Create("Account 2", 3000m);
        await repository.AddAsync(account1);
        await repository.AddAsync(account2);

        // Act
        var richAccounts = await repository.GetAccountsWithBalanceGreaterThanAsync(2000m);

        // Assert
        richAccounts.Should().HaveCount(1);
        richAccounts.First().Name.Should().Be("Account 2");
    }

    [Fact]
    public async Task CategoryRepository_GetByType_ShouldReturnCorrectCategories()
    {
        // Arrange
        var repository = new CategoryRepository();
        var incomeCategory = Category.Create(CategoryType.Income, "Salary");
        var expenseCategory = Category.Create(CategoryType.Expense, "Food");
        await repository.AddAsync(incomeCategory);
        await repository.AddAsync(expenseCategory);

        // Act
        var incomeCategories = await repository.GetByTypeAsync(CategoryType.Income);

        // Assert
        incomeCategories.Should().HaveCount(1);
        incomeCategories.First().Type.Should().Be(CategoryType.Income);
    }

    [Fact]
    public async Task OperationRepository_GetByAccount_ShouldReturnAccountOperations()
    {
        // Arrange
        var repository = new OperationRepository();
        var accountId = Guid.NewGuid();
        var operation1 = Operation.Create(OperationType.Income, accountId, 1000m, DateTime.Now);
        var operation2 = Operation.Create(OperationType.Expense, accountId, 500m, DateTime.Now);
        var operation3 = Operation.Create(OperationType.Income, Guid.NewGuid(), 2000m, DateTime.Now);

        await repository.AddAsync(operation1);
        await repository.AddAsync(operation2);
        await repository.AddAsync(operation3);

        // Act
        var accountOperations = await repository.GetByAccountAsync(accountId);

        // Assert
        accountOperations.Should().HaveCount(2);
        accountOperations.Should().Contain(o => o.Amount == 1000m);
        accountOperations.Should().Contain(o => o.Amount == 500m);
    }

    [Fact]
    public async Task OperationRepository_GetByDateRange_ShouldFilterByDate()
    {
        // Arrange
        var repository = new OperationRepository();
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);

        var operation1 =
            Operation.Create(OperationType.Income, Guid.NewGuid(), 1000m, new DateTime(2024, 1, 15));
        var operation2 =
            Operation.Create(OperationType.Expense, Guid.NewGuid(), 500m, new DateTime(2024, 2, 1));

        await repository.AddAsync(operation1);
        await repository.AddAsync(operation2);

        // Act
        var periodOperations = await repository.GetByDateRangeAsync(startDate, endDate);

        // Assert
        periodOperations.Should().HaveCount(1);
        periodOperations.First().Amount.Should().Be(1000m);
    }
}
