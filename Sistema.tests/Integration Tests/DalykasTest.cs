
using System;
using System.Data;
using MySql.Data.MySqlClient;
using Sistema;
using Xunit;

namespace Sistema.Tests.Integration_Tests
{
    public class DalykasTest : IDisposable
    {
        private const string ConnectionString =
           "server=localhost;port=3306;database=ais;username=root;password=;charset=utf8mb4;";

        private const string TestPrefix = "integration.test.dalykas.";

        private readonly MySqlConnection _conn;

        public DalykasTest()
        {
            _conn = new MySqlConnection(ConnectionString);
            _conn.Open();
            Cleanup();
        }

        [Fact]
        public void Dalykas_Sukurimas_TuriIssaugotiDuomenis()
        {
            var dalykas = new Dalykas
            {
                DalykasID = 1,
                DalykoPavadinimas = "Duomenų bazės",
                DestytojasID = 1
            };

            Assert.Equal(1, dalykas.DalykasID);
            Assert.Equal("Duomenų bazės", dalykas.DalykoPavadinimas);
            Assert.Equal(1, dalykas.DestytojasID);
        }

        [Fact]
        public void Dalykas_GalimaKeistiSavybes()
        {
            var dalykas = new Dalykas();

            dalykas.DalykasID = 2;
            dalykas.DalykoPavadinimas = "Programavimas";
            dalykas.DestytojasID = 2;

            Assert.Equal(2, dalykas.DalykasID);
            Assert.Equal("Programavimas", dalykas.DalykoPavadinimas);
            Assert.Equal(2, dalykas.DestytojasID);
        }

        [Fact]
        public void Dalykas_GalimaIsaugotiIDuomenuBaze()
        {
            var dalykas = new Dalykas();
            string pavadinimas = UniqueName("insert");

            bool inserted = dalykas.insertDalyka(pavadinimas);

            Assert.True(inserted);

            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM `dalykas` WHERE `Pavadinimas` = @p",
                _conn);
            cmd.Parameters.Add("@p", MySqlDbType.VarChar).Value = pavadinimas;

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            Assert.Equal(1, count);
        }
        [Fact]
        public void Dalykas_GalimaGautiIsDuomenuBazės()
        {
            var dalykas = new Dalykas();
            string pavadinimas = UniqueName("select");

            InsertTestDalykas(pavadinimas, 1);

            using var cmd = new MySqlCommand(
                "SELECT * FROM `dalykas` WHERE `Pavadinimas` = @p",
                _conn);

            cmd.Parameters.Add("@p", MySqlDbType.VarChar).Value = pavadinimas;

            DataTable table = dalykas.getDalyka(cmd);

            Assert.Single(table.Rows);
            Assert.Equal(pavadinimas,
                table.Rows[0]["Pavadinimas"].ToString());
            Assert.Equal(1,
                Convert.ToInt32(table.Rows[0][2]));
        }

        [Fact]
        public void Dalykas_GalimaAtnaujintiDuomenis()
        {
            var dalykas = new Dalykas();

            string originalName = UniqueName("update.before");
            string updatedName = UniqueName("update.after");

            int id = InsertTestDalykas(originalName, 1);

            bool updated = dalykas.updateDalyka(id, updatedName);

            Assert.True(updated);

            using var cmd = new MySqlCommand(
                "SELECT `Pavadinimas` FROM `dalykas` " +
                "WHERE `Dalykas ID` = @id",
                _conn);

            cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;

            DataTable table = dalykas.getDalyka(cmd);

            Assert.Single(table.Rows);
            Assert.Equal(updatedName,
                table.Rows[0]["Pavadinimas"].ToString());
        }

        [Fact]
        public void Dalykas_GalimaIstrintiIsDuomenuBazes()
        {
            var dalykas = new Dalykas();
            string pavadinimas = UniqueName("delete");

            int id = InsertTestDalykas(pavadinimas, 1);

            bool deleted = dalykas.deleteDalyka(id);

            Assert.True(deleted);
            Assert.False(DalykasExists(id));
        }

        [Fact]
        public void Dalykas_NeleidziaAtnaujintiNeegzistuojancioID()
        {
            var dalykas = new Dalykas();

            bool updated = dalykas.updateDalyka(
                -999, UniqueName("nonexistent"));

            Assert.False(updated);
        }

        [Fact]
        public void Dalykas_NeleidziaIstrintiNeegzistuojancioID()
        {
            var dalykas = new Dalykas();

            bool deleted = dalykas.deleteDalyka(-999);

            Assert.False(deleted);
        }

        [Fact]
        public void Dalykas_GaliTurėtiLietuviskusSimbolius()
        {
            var dalykas = new Dalykas
            {
                DalykasID = 3,
                DalykoPavadinimas = "Lietuvių kalba",
                DestytojasID = 1
            };

            Assert.Equal("Lietuvių kalba", dalykas.DalykoPavadinimas);
        }

        private int InsertTestDalykas(string pavadinimas, int destytojasID)
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO `dalykas` (`Pavadinimas`, `Dėstytojas ID`) " +
                "VALUES (@p, @id)",
                _conn);

            cmd.Parameters.Add("@p", MySqlDbType.VarChar).Value = pavadinimas;
            cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = destytojasID;

            cmd.ExecuteNonQuery();

            return Convert.ToInt32(cmd.LastInsertedId);
        }

        private bool DalykasExists(int id)
        {
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM `dalykas` " +
                "WHERE `Dalykas ID` = @id",
                _conn);

            cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static string UniqueName(string tag)
        {
            return $"{TestPrefix}{tag}.{Guid.NewGuid():N}";
        }

        public void Cleanup()
        {
            using var cmd = new MySqlCommand(
                "DELETE FROM `dalykas` WHERE `Pavadinimas` LIKE @pattern",
                _conn);

            cmd.Parameters.Add("@pattern", MySqlDbType.VarChar).Value =
                $"{TestPrefix}%";

            cmd.ExecuteNonQuery();
        }

        public void Dispose()
        {
            Cleanup();
            _conn.Dispose();
        }
    }
}
