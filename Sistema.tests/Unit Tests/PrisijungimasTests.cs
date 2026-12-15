using Sistema;

namespace Sistema.Tests;
public class PrisijungimasTests
{
    [Theory]
    [InlineData("slaptazodis", false)]
    [InlineData("55555", true)]
    [InlineData("4444", true)]
    [InlineData("333", false)]
    [InlineData("", false)]
    [InlineData("1919191919191919191", true)]
    [InlineData("20202020202020202020", true)]
    [InlineData("212121212121212121212", false)]
    public void IsValidSlaptazodis_CheckBoundaries(string Slaptazodis, bool expected)
    {
        Assert.Equal(expected, PrisijungimasRules.IsValidSlaptazodis(Slaptazodis));
    }
     [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void isValidId_CheckExpectedRange(int id, bool expected)
    {
        Assert.Equal(expected, PrisijungimasRules.IsValidId(id));
    }

    [Theory]
    [InlineData("Jonas", true)]
    [InlineData(" Jonas ", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void IsValidVardas_CheckExpectedResult(string? vardas, bool expected)
    {
        Assert.Equal(expected, PrisijungimasRules.IsValidVardas(vardas));
    }

    [Theory]
    [InlineData("Studentas", true)]
    [InlineData("Destytojas", true)]
    [InlineData("Administratorius", true)]
    [InlineData("studentas", false)]
    [InlineData("DESTYTOJAS", false)]
    [InlineData("Svecias", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void IsValidRole_CheckOrdinalMatchAndAllowedRoles(string? role, bool expected)
    {
        Assert.Equal(expected, PrisijungimasRules.IsValidRole(role));
    }

    [Fact]
    public void Validate_ValidParameters_DoesNotThrow()
    {
        var exception = Record.Exception(() =>
            PrisijungimasRules.Validate(1, "Jonas", "slaptazodis123", "Studentas"));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_InvalidId_ThrowsArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            PrisijungimasRules.Validate(0, "Jonas", "slaptazodis123", "Studentas"));

        Assert.Equal("id", ex.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_InvalidVardas_ThrowsArgumentException(string? vardas)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            PrisijungimasRules.Validate(1, vardas, "slaptazodis123", "Studentas"));

        Assert.Equal("vardas", ex.ParamName);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("123456789012345678901")]
    public void Validate_InvalidSlaptazodis_ThrowsArgumentException(string? slaptazodis)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            PrisijungimasRules.Validate(1, "Jonas", slaptazodis, "Studentas"));

        Assert.Equal("slaptazodis", ex.ParamName);
    }

    [Theory]
    [InlineData("studentas")]
    [InlineData("Svecias")]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_InvalidRole_ThrowsArgumentException(string? role)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            PrisijungimasRules.Validate(1, "Jonas", "slaptazodis123", role));

        Assert.Equal("role", ex.ParamName);
    }

    [Fact]
    public void Validate_ValidPrisijungimasObject_DoesNotThrow()
    {
        var prisijungimas = new Prisijungimas(10, "Aiste", "saugu123", "Destytojas");

        var exception = Record.Exception(() =>
            PrisijungimasRules.Validate(prisijungimas));

        Assert.Null(exception);
    }

    [Fact]
    public void Validate_NullPrisijungimasObject_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            PrisijungimasRules.Validate((Prisijungimas)null!));
    }

    [Fact]
    public void Validate_PrisijungimasObjectWithInvalidRole_ThrowsArgumentException()
    {
        var prisijungimas = new Prisijungimas
        {
            PrisijungimasID = 10,
            Vardas = "Aiste",
            Slaptazodis = "saugu123",
            Role = "NeteisingaRole"
        };

        var ex = Assert.Throws<ArgumentException>(() =>
            PrisijungimasRules.Validate(prisijungimas));

        Assert.Equal("role", ex.ParamName);
    }
}

