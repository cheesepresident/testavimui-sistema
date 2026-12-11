
using Xunit;
using Sistema;

namespace Sistema.Tests.Unit_Tests
{
    public class DestytojasTests
    {
        [Fact]
        public void Destytojas_Sukurimas_TuriIssaugotiDuomenis()
        {
            var destytojas = new Destytojas
            {
                DestytojasID = 1,
                vardas = "Jonas",
                pavarde = "Jonaitis",
                elektroninisPastas = "jonas@stud.lt",
                prisijungimoID = 10
            };

            Assert.Equal(1, destytojas.DestytojasID);
            Assert.Equal("Jonas", destytojas.vardas);
            Assert.Equal("Jonaitis", destytojas.pavarde);
            Assert.Equal("jonas@stud.lt", destytojas.elektroninisPastas);
            Assert.Equal(10, destytojas.prisijungimoID);
        }

        [Fact]
        public void Destytojas_GaliTurėtiTusciasTekstoSavybes()
        {
            var destytojas = new Destytojas
            {
                vardas = "",
                pavarde = "",
                elektroninisPastas = ""
            };

            Assert.Equal("", destytojas.vardas);
            Assert.Equal("", destytojas.pavarde);
            Assert.Equal("", destytojas.elektroninisPastas);
        }
    }
}
