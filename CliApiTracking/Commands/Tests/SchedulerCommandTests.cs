using Xunit;

namespace CliApiTracking.Commands.Tests;

public class SchedulerCommandTests()
{
    [Theory]
    [InlineData(15, "*/15 * * * *")]
    [InlineData(30, "*/30 * * * *")]
    [InlineData(60, "0 * * * *")]
    [InlineData(120, "0 */2 * * *")]
    [InlineData(180, "0 */3 * * *")]
    public void ConvertMinutesToCronExpression_ValidInput_ReturnsCorrectExpression(int minutes,
        string expectedExpression)
    {
        // Act
        var result = SchedulerCommand.ConvertMinutesToCronExpression(minutes);

        // Assert
        Assert.Equal(expectedExpression, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ConvertMinutesToCronExpression_NonPositiveMinutes_ThrowsArgumentException(int minutes)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            SchedulerCommand.ConvertMinutesToCronExpression(minutes));
    }

    [Theory]
    [InlineData(90)] // No divisible by 60
    [InlineData(150)] // No divisible by 60
    public void ConvertMinutesToCronExpression_InvalidMinutes_ThrowsArgumentException(int minutes)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            SchedulerCommand.ConvertMinutesToCronExpression(minutes));
    }

    [Fact]
    public void IsCronExpressionMatchingNow_MatchingExpression_ReturnsTrue()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var minutes = now.Minute;
        var cronExpression = $"{minutes} * * * *";

        // Act
        var result = SchedulerCommand.IsCronExpressionMatchingNow(cronExpression);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsCronExpressionMatchingNow_NonMatchingExpression_ReturnsFalse()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var futureMinute = ((now.Minute < 5 ? 30 : now.Minute) - 5) % 60;
        var cronExpression = $"{futureMinute} * * * *";

        // Act
        var result = SchedulerCommand.IsCronExpressionMatchingNow(cronExpression);

        // Assert
        Assert.False(result);
    }
}