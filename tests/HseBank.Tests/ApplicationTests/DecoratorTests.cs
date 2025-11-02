using Moq;

namespace HseBank.Tests.ApplicationTests;

public class DecoratorTests
{
    [Fact]
    public async Task TimingCommandDecorator_Execute_ShouldMeasureTime()
    {
        // Arrange
        var mockCommand = new Mock<ICommand>();
        var loggedData = new List<(string, TimeSpan)>();

        mockCommand.Setup(c => c.ExecuteAsync()).Returns(Task.CompletedTask);

        var decorator = new TimingCommandDecorator(
            mockCommand.Object, (name, duration) => loggedData.Add((name, duration)));

        // Act
        await decorator.ExecuteAsync();

        // Assert
        mockCommand.Verify(c => c.ExecuteAsync(), Times.Once);
        loggedData.Should().HaveCount(1);
        loggedData[0].Item1.Should().Be("ICommandProxy");
        loggedData[0].Item2.Should().BeGreaterThan(TimeSpan.Zero);
    }

    [Fact]
    public async Task TimingCommandDecorator_Undo_ShouldMeasureTime()
    {
        // Arrange
        var mockCommand = new Mock<ICommand>();
        var loggedData = new List<(string, TimeSpan)>();

        mockCommand.Setup(c => c.UndoAsync()).Returns(Task.CompletedTask);

        var decorator = new TimingCommandDecorator(
            mockCommand.Object, (name, duration) => loggedData.Add((name, duration)));

        // Act
        await decorator.UndoAsync();

        // Assert
        mockCommand.Verify(c => c.UndoAsync(), Times.Once);
        loggedData.Should().HaveCount(1);
        loggedData[0].Item1.Should().Be("ICommandProxy.Undo");
        loggedData[0].Item2.Should().BeGreaterThan(TimeSpan.Zero);
    }
}
