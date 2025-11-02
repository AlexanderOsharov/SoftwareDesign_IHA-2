using System;
using FluentAssertions;
using HseBank.Core.Entities;
using HseBank.Core.Enums;
using HseBank.Core.Exceptions;
using Xunit;

namespace HseBank.Tests.CoreTests;

public class CategoryTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateCategory()
    {
        // Arrange
        var type = CategoryType.Income;
        var name = "Salary";

        // Act
        var category = Category.Create(type, name);

        // Assert
        category.Should().NotBeNull();
        category.Type.Should().Be(type);
        category.Name.Should().Be(name);
        category.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Act & Assert
        Assert.Throws<DomainException>(() => Category.Create(CategoryType.Income, invalidName));
    }

    [Fact]
    public void Update_WithValidParameters_ShouldUpdateCategory()
    {
        // Arrange
        var category = Category.Create(CategoryType.Income, "Old Name");
        var newType = CategoryType.Expense;
        var newName = "New Name";

        // Act
        category.Update(newType, newName);

        // Assert
        category.Type.Should().Be(newType);
        category.Name.Should().Be(newName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_WithInvalidName_ShouldThrowDomainException(string invalidName)
    {
        // Arrange
        var category = Category.Create(CategoryType.Income, "Valid Name");

        // Act & Assert
        Assert.Throws<DomainException>(() => category.Update(CategoryType.Expense, invalidName));
    }

    [Fact]
    public void CreateWithId_WithValidParameters_ShouldCreateCategoryWithSpecifiedId()
    {
        // Arrange
        var id = Guid.NewGuid();
        var type = CategoryType.Expense;
        var name = "Groceries";

        // Act
        var category = Category.CreateWithId(id, type, name);

        // Assert
        category.Should().NotBeNull();
        category.Id.Should().Be(id);
        category.Type.Should().Be(type);
        category.Name.Should().Be(name);
    }
}
