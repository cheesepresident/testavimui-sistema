using System;
using Xunit;
using Sistema;

namespace Sistema.Tests
{
    public class StudentasRulesTests
    {
        [Theory]
        [InlineData("  Jonas  ", "Jonas")]
        [InlineData("Ąžuolas-Ūla", "Ąžuolas-Ūla")]
        [InlineData("   ", "")]
        [InlineData(null, "")]
        public void NormalizeName_TrimsAndHandlesNulls(string input, string expected)
        {
            string result = StudentasRules.NormalizeName(input);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("  JONAS.JON@STUD.LT  ", "jonas.jon@stud.lt")]
        [InlineData("Test@Example.COM", "test@example.com")]
        [InlineData("   ", "")]
        [InlineData(null, "")]
        public void NormalizeEmail_TrimsAndLowercases(string input, string expected)
        {
            string result = StudentasRules.NormalizeEmail(input);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("studentas@stud.lt", true)]
        [InlineData("vardas.pavarde@example.com", true)]
        [InlineData("invalid-email", false)]
        [InlineData("missingdot@localhost", false)]
        [InlineData("has space@example.com", false)]
        [InlineData("@missinguser.com", false)]
        [InlineData("", false)]
        public void IsValidEmailFormat_ChecksExpectedFormats(string email, bool expected)
        {
            bool result = StudentasRules.IsValidEmailFormat(email);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("", "Pavarde", "jonas@stud.lt")]
        [InlineData("J", "Pavarde", "jonas@stud.lt")]
        [InlineData("Jonas123", "Pavarde", "jonas@stud.lt")]
        [InlineData("Jonas", "", "jonas@stud.lt")]
        [InlineData("Jonas", "P", "jonas@stud.lt")]
        [InlineData("Jonas", "Pavarde", "blogas-pastas")]
        [InlineData("Jonas", "Pavarde", "jonas@stud.lt", "123456789012345678901")]
        public void ValidateForInsert_InvalidNonDbFields_ThrowsArgumentException(
            string vardas,
            string pavarde,
            string elpastas,
            string grupesId = null)
        {
            Assert.Throws<ArgumentException>(() =>
                StudentasRules.ValidateForInsert(vardas, pavarde, elpastas, grupesId));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-50)]
        public void ValidateForUpdate_InvalidId_ThrowsArgumentOutOfRangeException(int invalidId)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                StudentasRules.ValidateForUpdate(invalidId, "Jonas", "Jonaitis", "jonas@stud.lt"));
        }

        [Theory]
        [InlineData("", "Jonaitis", "jonas@stud.lt")]
        [InlineData("Jonas", "123", "jonas@stud.lt")]
        [InlineData("Jonas", "Jonaitis", "not-an-email")]
        public void ValidateForUpdate_InvalidFieldsWithValidId_ThrowsArgumentException(
            string vardas,
            string pavarde,
            string elpastas)
        {
            Assert.Throws<ArgumentException>(() =>
                StudentasRules.ValidateForUpdate(1, vardas, pavarde, elpastas));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void ValidateForDelete_InvalidId_ThrowsArgumentOutOfRangeException(int invalidId)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                StudentasRules.ValidateForDelete(invalidId));
        }
    }
}