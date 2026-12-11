
using Xunit;
using Sistema;

namespace Sistema.Tests.Unit_Tests
{
    public class GrupeTests
    {
        [Fact]
        public void Grupe_Sukurimas_TuriIssaugotiDuomenis()
        {
            var grupe = new Grupe
            {
                GrupeID = 1,
                GrupesPavadinimas = "IF-24",
                StudentoID = 10
            };

            Assert.Equal(1, grupe.GrupeID);
            Assert.Equal("IF-24", grupe.GrupesPavadinimas);
            Assert.Equal(10, grupe.StudentoID);
        }

        [Fact]
        public void Grupe_GaliTurėtiTusciaPavadinima()
        {
            var grupe = new Grupe
            {
                GrupesPavadinimas = ""
            };

            Assert.Equal("", grupe.GrupesPavadinimas);
        }
    }
}
