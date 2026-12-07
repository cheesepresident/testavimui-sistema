
namespace Sistema.Tests;

public class PazymysRulesTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(5, true)]
    [InlineData(10, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(11, false)]
    [InlineData(int.MinValue, false)]
    [InlineData(int.MaxValue, false)]
    public void IsValidPazymys_ChecksBoundaryRange(int pazymys, bool expected)
    {
        Assert.Equal(expected, PazymysRules.IsValidPazymys(pazymys));
    }

    [Fact]
    public void ValidateInsertInput_ValidInputs_DoesNotThrow()
    {
        var ex = Record.Exception(() => PazymysRules.ValidateInsertInput(1, 2, 10));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData(0, 2, 8, "studentasId")]
    [InlineData(-3, 2, 8, "studentasId")]
    [InlineData(1, 0, 8, "dalykasId")]
    [InlineData(1, -2, 8, "dalykasId")]
    [InlineData(1, 2, 0, "pazymysReiksme")]
    [InlineData(1, 2, 11, "pazymysReiksme")]
    public void ValidateInsertInput_InvalidInput_ThrowsArgumentOutOfRangeExceptionWithParamName(
        int studentasId,
        int dalykasId,
        int pazymysReiksme,
        string expectedParamName)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            PazymysRules.ValidateInsertInput(studentasId, dalykasId, pazymysReiksme));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(2, false)]
    public void WasSingleRowAffected_ChecksExactOneRow(int affectedRows, bool expected)
    {
        Assert.Equal(expected, PazymysRules.WasSingleRowAffected(affectedRows));
    }
}