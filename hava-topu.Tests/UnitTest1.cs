using FluentAssertions;

namespace hava_topu.Tests.UnitTests;

public class CanaryTest
{
    [Fact]
    public void True_Should_Be_True()
    {
        // Arrange
        var value = true;

        // Act & Assert
        value.Should().BeTrue();
    }
}
