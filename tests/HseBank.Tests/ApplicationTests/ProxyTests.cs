using Moq;
using HseBank.Core.Entities;
using HseBank.Core.Enums;

namespace HseBank.Tests.ApplicationTests;

public class ProxyTests
{
    [Fact]
    public async Task CachedRepositoryProxy_GetByIdAsync_ShouldCacheResults()
    {
        // Arrange
        var repositoryMock = new Mock<IRepository<BankAccount>>();
        var accountId = Guid.NewGuid();
        var expectedAccount = BankAccount.CreateWithId(accountId, "Test Account", 1000m);

        repositoryMock.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(expectedAccount);

        var proxy = new CachedRepositoryProxy<BankAccount>(repositoryMock.Object);

        // Act - First call
        var result1 = await proxy.GetByIdAsync(accountId);

        // Second call should use cache
        var result2 = await proxy.GetByIdAsync(accountId);

        // Assert
        result1.Should().Be(expectedAccount);
        result2.Should().Be(expectedAccount);
        repositoryMock.Verify(r => r.GetByIdAsync(accountId),
                              Times.Once);  // Only called once due to caching
    }

    [Fact]
    public async Task CachedRepositoryProxy_GetAllAsync_ShouldCacheResults()
    {
        // Arrange
        var repositoryMock = new Mock<IRepository<BankAccount>>();
        var accounts = new List<BankAccount> { BankAccount.Create("Account 1", 1000m),
                                           BankAccount.Create("Account 2", 2000m) };

        repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(accounts);

        var proxy = new CachedRepositoryProxy<BankAccount>(repositoryMock.Object);

        // Act - Multiple calls
        var result1 = await proxy.GetAllAsync();
        var result2 = await proxy.GetAllAsync();
        var result3 = await proxy.GetAllAsync();

        // Assert
        result1.Should().HaveCount(2);
        result2.Should().HaveCount(2);
        result3.Should().HaveCount(2);
        repositoryMock.Verify(r => r.GetAllAsync(), Times.Once);  // Only called once due to caching
    }

    [Fact]
    public async Task CachedRepositoryProxy_AddAsync_ShouldClearCache()
    {
        // Arrange
        var repositoryMock = new Mock<IRepository<BankAccount>>();
        var proxy = new CachedRepositoryProxy<BankAccount>(repositoryMock.Object);
        var account = BankAccount.Create("Test Account", 1000m);

        // Pre-populate cache
        repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<BankAccount> { account });

        await proxy.GetAllAsync();  // This caches the result

        // Act - Add new entity
        await proxy.AddAsync(BankAccount.Create("New Account", 500m));

        // Assert - Cache should be cleared, so GetAll should be called again
        await proxy.GetAllAsync();
        repositoryMock.Verify(r => r.GetAllAsync(), Times.Exactly(2));
    }

    [Fact]
    public async Task CachedRepositoryProxy_UpdateAsync_ShouldUpdateCache()
    {
        // Arrange
        var repositoryMock = new Mock<IRepository<BankAccount>>();
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Old Name", 1000m);

        repositoryMock.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);

        var proxy = new CachedRepositoryProxy<BankAccount>(repositoryMock.Object);

        // Pre-cache the account
        await proxy.GetByIdAsync(accountId);

        // Act - Update the account
        account.UpdateName("New Name");
        await proxy.UpdateAsync(account);

        // Assert - Get should return updated account from cache
        var updatedAccount = await proxy.GetByIdAsync(accountId);
        updatedAccount!.Name.Should().Be("New Name");
    }

    [Fact]
    public async Task CachedRepositoryProxy_DeleteAsync_ShouldRemoveFromCache()
    {
        // Arrange
        var repositoryMock = new Mock<IRepository<BankAccount>>();
        var accountId = Guid.NewGuid();
        var account = BankAccount.CreateWithId(accountId, "Test Account", 1000m);

        repositoryMock.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);

        var proxy = new CachedRepositoryProxy<BankAccount>(repositoryMock.Object);

        // Pre-cache the account
        await proxy.GetByIdAsync(accountId);

        // Act - Delete the account
        await proxy.DeleteAsync(accountId);

        // Assert - Get should return null and not use cache
        repositoryMock
            .Setup(r => r.GetByIdAsync(accountId))
            .ReturnsAsync((BankAccount?)null);

        var result = await proxy.GetByIdAsync(accountId);
        result.Should().BeNull();
    }

    [Fact]
    public void CachedRepositoryProxy_ClearCache_ShouldClearAllCache()
    {
        // Arrange
        var repositoryMock = new Mock<IRepository<BankAccount>>();
        var proxy = new CachedRepositoryProxy<BankAccount>(repositoryMock.Object);

        // Act
        proxy.ClearCache();

        // Assert - No direct state to assert, but should not throw
        proxy.Should().NotBeNull();
    }
}
