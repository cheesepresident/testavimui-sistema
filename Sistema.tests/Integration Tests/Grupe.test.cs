
using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using Xunit;
using Sistema;

namespace Sistema.Tests.Integration_Tests
{
    public class GrupeTest : IDisposable
    {
        private readonly string connectionString =
            "server=localhost;port=3306;database=ais;username=root;password=;charset=utf8mb4;";

        private readonly Sistema.Grupe grupe = new Sistema.Grupe();

        private readonly string testGrupesPavadinimas =
            "integration.grupe.test";

        private const int TestStudentoID = 1;

        private void Cleanup()
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "DELETE FROM `grupė` WHERE `Pavadinimas` = @pavadinimas",
                    connection))
                {
                    command.Parameters.AddWithValue(
                        "@pavadinimas", testGrupesPavadinimas);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Dispose()
        {
            Cleanup();
        }

        [Fact]
        public void InsertGrupe_TuriIdetiGrupeIDuomenuBaze()
        {
            Cleanup();

            bool result = grupe.insertGrupe(
                testGrupesPavadinimas, TestStudentoID);

            Assert.True(result);

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM `grupė` " +
                    "WHERE `Pavadinimas` = @pavadinimas AND `Studentas ID` = @studentoId",
                    connection))
                {
                    command.Parameters.AddWithValue(
                        "@pavadinimas", testGrupesPavadinimas);

                    command.Parameters.AddWithValue(
                        "@studentoId", TestStudentoID);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    Assert.Equal(1, count);
                }
            }
        }

        [Fact]
        public void GetGrupe_TuriGrazintiGrupiuSarasa()
        {
            Cleanup();

            int id = InsertTestGrupe();

            using (var command = new MySqlCommand(
                "SELECT * FROM `grupė` WHERE `Grupė ID` = @id"))
            {
                command.Parameters.AddWithValue("@id", id);

                DataTable table = grupe.getGrupe(command);

                Assert.Single(table.Rows.Cast<DataRow>());

                Assert.Equal(
                    testGrupesPavadinimas,
                    table.Rows[0]["Pavadinimas"].ToString());
            }
        }

        [Fact]
        public void UpdateGrupe_TuriAtnaujintiGrupesPavadinima()
        {
            Cleanup();

            int id = InsertTestGrupe();

            bool result = grupe.updateGrupe(
                id, "integration.grupe.atnaujinta");

            Assert.True(result);

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT `Pavadinimas` FROM `grupė` WHERE `Grupė ID` = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    Assert.Equal(
                        "integration.grupe.atnaujinta",
                        command.ExecuteScalar().ToString());
                }
            }
        }

        [Fact]
        public void DeleteGrupe_TuriIstrintiGrupe()
        {
            Cleanup();

            int id = InsertTestGrupe();

            bool result = grupe.deleteGrupe(id);

            Assert.True(result);

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT COUNT(*) FROM `grupė` WHERE `Grupė ID` = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    Assert.Equal(0, count);
                }
            }
        }

        [Fact]
        public void UpdateGrupeSuKomanda_TuriAtnaujintiGrupe()
        {
            Cleanup();

            int id = InsertTestGrupe();

            using (var command = new MySqlCommand(
                "UPDATE `grupė` SET `Pavadinimas` = @pavadinimas WHERE `Grupė ID` = @id"))
            {
                command.Parameters.AddWithValue(
                    "@pavadinimas", "integration.grupe.command");

                command.Parameters.AddWithValue("@id", id);

                bool result = grupe.updateGrupe(command);

                Assert.True(result);
            }

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "SELECT `Pavadinimas` FROM `grupė` WHERE `Grupė ID` = @id",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    Assert.Equal(
                        "integration.grupe.command",
                        command.ExecuteScalar().ToString());
                }
            }
        }

        private int InsertTestGrupe()
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (var command = new MySqlCommand(
                    "INSERT INTO `grupė` (`Studentas ID`, `Pavadinimas`) " +
                    "VALUES (@studentoId, @pavadinimas)",
                    connection))
                {
                    command.Parameters.AddWithValue(
                        "@studentoId", TestStudentoID);

                    command.Parameters.AddWithValue(
                        "@pavadinimas", testGrupesPavadinimas);

                    command.ExecuteNonQuery();
                }

                using (var command = new MySqlCommand(
                    "SELECT `Grupė ID` FROM `grupė` WHERE `Pavadinimas` = @pavadinimas",
                    connection))
                {
                    command.Parameters.AddWithValue(
                        "@pavadinimas", testGrupesPavadinimas);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}
