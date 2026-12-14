
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using Xunit;
using Sistema;

namespace Sistema.Tests.Integration_Tests
{
    public class DestytojasTest : IDisposable
    {
        private readonly string connectionString =
           "server=localhost;port=3306;database=ais;username=root;password=;charset=utf8mb4;";

        private readonly Destytojas destytojas = new Destytojas();

        private readonly string testEmail =
            "integration.destytojas.test@stud.lt";

        private void Cleanup()
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "DELETE FROM `dėstytojas` WHERE `Elektroninis paštas` = @email",
                    connection))
                {
                    command.Parameters.AddWithValue("@email", testEmail);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Dispose()
        {
            Cleanup();
        }

        [Fact]
        public void InsertDestytojas_TuriIdetiDestytojaIDuomenuBaze()
        {
            Cleanup();

            bool result = destytojas.insertDestytojas(
                "Jonas", "Jonaitis", testEmail);

            Assert.True(result);

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM `dėstytojas` WHERE `Elektroninis paštas` = @email",
                    connection))
                {
                    command.Parameters.AddWithValue("@email", testEmail);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    Assert.Equal(1, count);
                }
            }
        }

        [Fact]
        public void GetDestytojas_TuriGrazintiDestytojuSarasa()
        {
            Cleanup();

            int id = InsertTestDestytojas();

            using (var command = new MySqlCommand(
                "SELECT * FROM `dėstytojas` WHERE `Dėstytojas ID` = @id"))
            {
                command.Parameters.AddWithValue("@id", id);

                DataTable table = destytojas.getDestytojas(command);

                Assert.Single(table.Rows.Cast<DataRow>());

                Assert.Equal(
                    "Jonas",
                    table.Rows[0]["Vardas"].ToString());
            }
        }

        [Fact]
        public void UpdateDestytojas_TuriAtnaujintiDestytojoDuomenis()
        {
            Cleanup();

            int id = InsertTestDestytojas();

            bool result = destytojas.updateDestytojas(
                id,
                "Petras",
                "Petraitis",
                testEmail);

            Assert.True(result);

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT `Vardas` FROM `dėstytojas` WHERE `Dėstytojas ID` = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    Assert.Equal(
                        "Petras",
                        command.ExecuteScalar().ToString());
                }
            }
        }

        [Fact]
        public void DeleteDestytojas_TuriIstrintiDestytoja()
        {
            Cleanup();

            int id = InsertTestDestytojas();

            bool result = destytojas.deleteDestytojas(id);

            Assert.True(result);

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM `dėstytojas` WHERE `Dėstytojas ID` = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    Assert.Equal(0, count);
                }
            }
        }

        [Fact]
        public void GetDestytojus_TuriGrazintiDestytojuSarasa()
        {
            Cleanup();

            int id = InsertTestDestytojas();

            using (var command = new MySqlCommand(
                "SELECT * FROM `dėstytojas` WHERE `Dėstytojas ID` = @id"))
            {
                command.Parameters.AddWithValue("@id", id);

                DataTable table = destytojas.getDestytojus(command);

                Assert.Single(table.Rows.Cast<DataRow>());
            }
        }

        private int InsertTestDestytojas()
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "INSERT INTO `dėstytojas` (`Vardas`, `Pavardė`, `Elektroninis paštas`) " +
                    "VALUES (@v, @p, @e)",
                    connection))
                {
                    command.Parameters.AddWithValue("@v", "Jonas");
                    command.Parameters.AddWithValue("@p", "Jonaitis");
                    command.Parameters.AddWithValue("@e", testEmail);

                    command.ExecuteNonQuery();
                }

                using (var command = new MySqlCommand(
                    "SELECT `Dėstytojas ID` FROM `dėstytojas` WHERE `Elektroninis paštas` = @email",
                    connection))
                {
                    command.Parameters.AddWithValue("@email", testEmail);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}
