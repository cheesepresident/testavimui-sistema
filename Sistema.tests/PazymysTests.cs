using Moq;
using Sistema;
using Xunit;

namespace Sistema.Tests;

public class PazymysTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(5, true)]
    [InlineData(10, true)]
    [InlineData(0, false)]
    [InlineData(11, false)]
    [InlineData(-2, false)]
    public void IsValidPazymys_ChecksExpectedRange(int grade, bool expected)
    {
        Assert.Equal(expected, PazymysRules.IsValidPazymys(grade));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(2, false)]
    [InlineData(-1, false)]
    public void WasSingleRowAffected_ReturnsTrueOnlyForOneRow(int affectedRows, bool expected)
    {
        Assert.Equal(expected, PazymysRules.WasSingleRowAffected(affectedRows));
    }

    [Theory]
    [InlineData(0, 1, 8)]
    [InlineData(-5, 1, 8)]
    [InlineData(1, 0, 8)]
    [InlineData(1, -2, 8)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 11)]
    public void ValidateInsertInput_InvalidInputs_ThrowsArgumentOutOfRangeException(
        int studentasId, int dalykasId, int pazymys)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            PazymysRules.ValidateInsertInput(studentasId, dalykasId, pazymys));
    }

    [Fact]
    public void InsertPazymys_ValidInputAndOneRowAffected_ReturnsTrueAndCallsRepositoryOnce()
    {
        var mockRepo = new Mock<IPazymysRepository>();
        mockRepo.Setup(r => r.InsertPazymys(10, 3, 9)).Returns(1);

        var pazymys = new Pazymys(mockRepo.Object);
        bool result = pazymys.InsertPazymys(10, 3, 9);

        Assert.True(result);
        mockRepo.Verify(r => r.InsertPazymys(10, 3, 9), Times.Once);
    }

    [Fact]
    public void InsertPazymys_ValidInputAndZeroRowsAffected_ReturnsFalse()
    {
        var mockRepo = new Mock<IPazymysRepository>();
        mockRepo.Setup(r => r.InsertPazymys(10, 3, 9)).Returns(0);

        var pazymys = new Pazymys(mockRepo.Object);
        bool result = pazymys.InsertPazymys(10, 3, 9);

        Assert.False(result);
        mockRepo.Verify(r => r.InsertPazymys(10, 3, 9), Times.Once);
    }

    [Fact]
    public void InsertPazymys_InvalidGrade_ThrowsBeforeCallingRepository()
    {
        var mockRepo = new Mock<IPazymysRepository>();
        var pazymys = new Pazymys(mockRepo.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => pazymys.InsertPazymys(10, 3, 12));
        mockRepo.Verify(
            r => r.InsertPazymys(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public void DeletePazymys_ValidInputAndOneRowAffected_ReturnsTrueAndCallsRepositoryOnce()
    {
        var mockRepo = new Mock<IPazymysRepository>();
        mockRepo.Setup(r => r.DeletePazymys(10, 3, 9)).Returns(1);

        var pazymys = new Pazymys(mockRepo.Object);
        bool result = pazymys.DeletePazymys(10, 3, 9);

        Assert.True(result);
        mockRepo.Verify(r => r.DeletePazymys(10, 3, 9), Times.Once);
    }

    [Fact]
    public void DeletePazymys_InvalidStudentId_ThrowsBeforeCallingRepository()
    {
        var mockRepo = new Mock<IPazymysRepository>();
        var pazymys = new Pazymys(mockRepo.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => pazymys.DeletePazymys(0, 3, 9));
        mockRepo.Verify(
            r => r.DeletePazymys(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }
}