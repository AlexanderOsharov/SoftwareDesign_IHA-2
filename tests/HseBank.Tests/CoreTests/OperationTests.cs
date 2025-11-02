using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.CoreTests;

public class OperationTests
{
    [Fact]
    public void Create_ValidParameters_ShouldCreateOperation()
    {
        // Arrange
        var type = OperationType.Income;
        var bankAccountId = Guid.NewGuid();
        var amount = 1000m;
        var date = DateTime.Now;
        var description = "Test Operation";
        var categoryId = Guid.NewGuid();

        // Act
        var operation = Operation.Create(type, bankAccountId, amount, date, description, categoryId);

        // Assert
        operation.Should().NotBeNull();
        operation.Id.Should().NotBe(Guid.Empty);
        operation.Type.Should().Be(type);
        operation.BankAccountId.Should().Be(bankAccountId);
        operation.Amount.Should().Be(amount);
        operation.Date.Should().Be(date);
        operation.Description.Should().Be(description);
        operation.CategoryId.Should().Be(categoryId);
    }

    [Fact]
    public void Create_ZeroAmount_ShouldThrowDomainException()
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => Operation.Create(OperationType.Income, Guid.NewGuid(), 0m, DateTime.Now));
    }

    [Fact]
    public void Create_NegativeAmount_ShouldThrowDomainException()
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => Operation.Create(OperationType.Income, Guid.NewGuid(), -100m, DateTime.Now));
    }

    [Fact]
    public void CreateWithId_ValidParameters_ShouldCreateOperationWithSpecifiedId()
    {
        // Arrange
        var id = Guid.NewGuid();
        var type = OperationType.Expense;
        var bankAccountId = Guid.NewGuid();
        var amount = 500m;
        var date = DateTime.Now;

        // Act
        var operation = Operation.CreateWithId(id, type, bankAccountId, amount, date);

        // Assert
        operation.Id.Should().Be(id);
        operation.Type.Should().Be(type);
        operation.Amount.Should().Be(amount);
    }

    [Fact]
    public void Update_ValidParameters_ShouldUpdateOperation()
    {
        // Arrange
        var operation =
            Operation.Create(OperationType.Income, Guid.NewGuid(), 1000m, DateTime.Now, "Old Desc");
        var newType = OperationType.Expense;
        var newBankAccountId = Guid.NewGuid();
        var newAmount = 500m;
        var newDate = DateTime.Now.AddDays(1);
        var newDescription = "New Description";

        // Act
        operation.Update(newType, newBankAccountId, newAmount, newDate, newDescription);

        // Assert
        operation.Type.Should().Be(newType);
        operation.BankAccountId.Should().Be(newBankAccountId);
        operation.Amount.Should().Be(newAmount);
        operation.Date.Should().Be(newDate);
        operation.Description.Should().Be(newDescription);
    }

    [Fact]
    public void Update_InvalidAmount_ShouldThrowDomainException()
    {
        // Arrange
        var operation = Operation.Create(OperationType.Income, Guid.NewGuid(), 1000m, DateTime.Now);

        // Act & Assert
        Assert.Throws<DomainException>(
            () => operation.Update(OperationType.Expense, Guid.NewGuid(), -100m, DateTime.Now));
    }
}
