using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.ApplicationTests;

public class DomainFactoryTests
{
    private readonly DomainFactory _factory;

    public DomainFactoryTests()
    {
        _factory = new DomainFactory();
    }

    [Fact]
    public void CreateBankAccount_ValidParameters_ShouldCreateAccount()
    {
        // Arrange
        var name = "Test Account";
        var initialBalance = 1000m;

        // Act
        var account = _factory.CreateBankAccount(name, initialBalance);

        // Assert
        account.Should().NotBeNull();
        account.Name.Should().Be(name);
        account.Balance.Should().Be(initialBalance);
        account.InitialBalance.Should().Be(initialBalance);
        account.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void CreateCategory_ValidParameters_ShouldCreateCategory()
    {
        // Arrange
        var type = CategoryType.Income;
        var name = "Salary";

        // Act
        var category = _factory.CreateCategory(type, name);

        // Assert
        category.Should().NotBeNull();
        category.Type.Should().Be(type);
        category.Name.Should().Be(name);
        category.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void CreateOperation_ValidParameters_ShouldCreateOperation()
    {
        // Arrange
        var type = OperationType.Expense;
        var bankAccountId = Guid.NewGuid();
        var amount = 500m;
        var date = DateTime.Now;
        var description = "Test Operation";
        var categoryId = Guid.NewGuid();

        // Act
        var operation =
            _factory.CreateOperation(type, bankAccountId, amount, date, description, categoryId);

        // Assert
        operation.Should().NotBeNull();
        operation.Type.Should().Be(type);
        operation.BankAccountId.Should().Be(bankAccountId);
        operation.Amount.Should().Be(amount);
        operation.Date.Should().Be(date);
        operation.Description.Should().Be(description);
        operation.CategoryId.Should().Be(categoryId);
        operation.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void CreateOperation_WithoutOptionalParameters_ShouldCreateOperation()
    {
        // Arrange
        var type = OperationType.Income;
        var bankAccountId = Guid.NewGuid();
        var amount = 1000m;
        var date = DateTime.Now;

        // Act
        var operation = _factory.CreateOperation(type, bankAccountId, amount, date);

        // Assert
        operation.Should().NotBeNull();
        operation.Description.Should().BeNull();
        operation.CategoryId.Should().BeNull();
    }
}
