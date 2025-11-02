using System;
using FluentAssertions;
using HseBank.Core.Entities;
using HseBank.Core.Exceptions;
using Xunit;

namespace HseBank.Tests.CoreTests;

public class BankAccountTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateAccount()
    {
        // Arrange
        var name = "Test Account";
        var initialBalance = 1000m;

        // Act
        var account = BankAccount.Create(name, initialBalance);

        // Assert
        account.Should().NotBeNull();
        account.Name.Should().Be(name);
        account.Balance.Should().Be(initialBalance);
        account.InitialBalance.Should().Be(initialBalance);
        account.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => BankAccount.Create(invalidName));
    }

    [Fact]
    public void Create_WithNegativeInitialBalance_ShouldThrowDomainException()
    {
        // Arrange
        var name = "Test Account";
        var negativeBalance = -100m;

        // Act & Assert
        Assert.Throws<DomainException>(() => BankAccount.Create(name, negativeBalance));
    }

    [Fact]
    public void UpdateName_WithValidName_ShouldUpdateName()
    {
        // Arrange
        var account = BankAccount.Create("Old Name");
        var newName = "New Name";

        // Act
        account.UpdateName(newName);

        // Assert
        account.Name.Should().Be(newName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateName_WithInvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Arrange
        var account = BankAccount.Create("Valid Name");

        // Act & Assert
        Assert.Throws<DomainException>(() => account.UpdateName(invalidName));
    }

    [Fact]
    public void AddToBalance_WithPositiveAmount_ShouldIncreaseBalance()
    {
        // Arrange
        var account = BankAccount.Create("Test Account", 1000m);
        var amountToAdd = 500m;

        // Act
        account.AddToBalance(amountToAdd);

        // Assert
        account.Balance.Should().Be(1500m);
    }

    [Fact]
    public void AddToBalance_WithNegativeAmount_ShouldThrowDomainException()
    {
        // Arrange
        var account = BankAccount.Create("Test Account");
        var negativeAmount = -100m;

        // Act & Assert
        Assert.Throws<DomainException>(() => account.AddToBalance(negativeAmount));
    }

    [Fact]
    public void SubtractFromBalance_WithPositiveAmount_ShouldDecreaseBalance()
    {
        // Arrange
        var account = BankAccount.Create("Test Account", 1000m);
        var amountToSubtract = 500m;

        // Act
        account.SubtractFromBalance(amountToSubtract);

        // Assert
        account.Balance.Should().Be(500m);
    }

    [Fact]
    public void SubtractFromBalance_WithNegativeAmount_ShouldThrowDomainException()
    {
        // Arrange
        var account = BankAccount.Create("Test Account");
        var negativeAmount = -100m;

        // Act & Assert
        Assert.Throws<DomainException>(() => account.SubtractFromBalance(negativeAmount));
    }

    [Fact]
    public void SubtractFromBalance_WithInsufficientBalance_ShouldThrowDomainException()
    {
        // Arrange
        var account = BankAccount.Create("Test Account", 100m);
        var excessiveAmount = 200m;

        // Act & Assert
        Assert.Throws<DomainException>(() => account.SubtractFromBalance(excessiveAmount));
    }

    [Fact]
    public void SetBalance_ShouldUpdateBalance()
    {
        // Arrange
        var account = BankAccount.Create("Test Account", 100m);
        var newBalance = 500m;

        // Act
        account.SetBalance(newBalance);

        // Assert
        account.Balance.Should().Be(newBalance);
    }
}
