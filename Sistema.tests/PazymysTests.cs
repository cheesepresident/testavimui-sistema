
namespace Sistema.Tests;

public class PazymysTests
{
    [Fact]
    public void ValidGrade_HappyPath_ReturnsTrue()
    {
        // Arrange
        int grade = 9;

        // Actdotnet test --logger "console;verbosity=detailed
        bool isValid = grade >= 1 && grade <= 10;

        // Assert
        Assert.True(isValid);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(10, true)]
    [InlineData(0, false)]
    [InlineData(11, false)]
    [InlineData(-5, false)]
    public void GradeBoundaries_EdgeAndNegativeCases(int grade, bool expected)
    {
        bool isValid = grade >= 1 && grade <= 10;

        Assert.Equal(expected, isValid);
    }
}