
using System;
using System.Data;
using MySql.Data.MySqlClient;
using Sistema;
using Xunit;

namespace Sistema.Tests.Integration_Tests
{
    public class AdministratoriusIntegrationTests : IDisposable
    {
        private const string ConnectionString =
            "server=localhost;port=3306;database=ais;username=root;password=;charset=utf8mb4;";

        private const string TestEmailPrefix = "integration.admin.";
        private const string TestEmailDomain = "@example.com";

        private readonly MySqlConnection _conn;

        public AdministratoriusIntegrationTests()
        {
            _conn = new MySqlConnection(ConnectionString);
            _conn.Open();
            Cleanup();
        }

        [Fact]
        public void Administratorius_Sukurimas_TuriIssaugotiDuomenis()
        {
            var administratorius = new Administratorius
            {
                AdministratoriusID = 1,
                Vardas = "Milda",
                Pavarde = "Butkiene",
                elektroninisPastas = UniqueEmail("insert"),
                prisijungimoID = 1
            };

            using var cmd = new MySqlCommand(
                @"INSERT INTO `administratorius`
                (`Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`)
                VALUES (@vardas, @pavardė, @email, @prisijungimasID)",
                _conn);

            cmd.Parameters.AddWithValue("@vardas", administratorius.Vardas);
            cmd.Parameters.AddWithValue("@pavardė", administratorius.Pavarde);
            cmd.Parameters.AddWithValue("@email", administratorius.elektroninisPastas);
            cmd.Parameters.AddWithValue("@prisijungimasID", administratorius.prisijungimoID);

            int result = cmd.ExecuteNonQuery();

            Assert.Equal(1, result);

            using var selectCmd = new MySqlCommand(
                @"SELECT `Administratorius ID`, `Vardas`, `Pavardė`,
                `Elektroninis paštas`, `Prisijungimas ID`
                FROM `administratorius`
                WHERE `Elektroninis paštas` = @email",
                _conn);

            selectCmd.Parameters.AddWithValue(
                "@email", administratorius.elektroninisPastas);

            DataTable table = GetAdministratorius(selectCmd);

            Assert.Single(table.Rows);

            Assert.Equal("Milda", table.Rows[0]["Vardas"].ToString());
            Assert.Equal("Butkiene", table.Rows[0]["Pavardė"].ToString());
            Assert.Equal(administratorius.elektroninisPastas,
                table.Rows[0]["Elektroninis paštas"].ToString());
            Assert.Equal(1, Convert.ToInt32(
                table.Rows[0]["Prisijungimas ID"]));
        }

        [Fact]
        public void Administratorius_GalimaAtnaujintiDuomenis()
        {
            string email = UniqueEmail("update.before");
            string updatedEmail = UniqueEmail("update.after");

            int id = InsertAdministratorius(
                "Tomas", "Kairys", email, 2);

            using var cmd = new MySqlCommand(
                @"UPDATE `administratorius`
                SET `Vardas` = @vardas,
                    `Pavardė` = @pavardė,
                    `Elektroninis paštas` = @email
                WHERE `Administratorius ID` = @id",
                _conn);

            cmd.Parameters.AddWithValue("@vardas", "Tomas");
            cmd.Parameters.AddWithValue("@pavardė", "Kairys-Naujas");
            cmd.Parameters.AddWithValue("@email", updatedEmail);
            cmd.Parameters.AddWithValue("@id", id);

            int result = cmd.ExecuteNonQuery();

            Assert.Equal(1, result);

            using var selectCmd = new MySqlCommand(
                @"SELECT `Vardas`, `Pavardė`, `Elektroninis paštas`
                FROM `administratorius`
                WHERE `Administratorius ID` = @id",
                _conn);

            selectCmd.Parameters.AddWithValue("@id", id);

            DataTable table = GetAdministratorius(selectCmd);

            Assert.Single(table.Rows);
            Assert.Equal("Tomas", table.Rows[0]["Vardas"].ToString());
            Assert.Equal("Kairys-Naujas", table.Rows[0]["Pavardė"].ToString());
            Assert.Equal(updatedEmail,
                table.Rows[0]["Elektroninis paštas"].ToString());
        }

        [Fact]
        public void Administratorius_GalimaIstrintiIsDuomenuBazes()
        {
            string email = UniqueEmail("delete");

            int id = InsertAdministratorius(
                "Milda", "Butkiene", email, 1);

            using var cmd = new MySqlCommand(
                @"DELETE FROM `administratorius`
                WHERE `Administratorius ID` = @id",
                _conn);

            cmd.Parameters.AddWithValue("@id", id);

            int result = cmd.ExecuteNonQuery();

            Assert.Equal(1, result);
            Assert.False(AdministratoriusExists(id));
        }

        [Fact]
        public void Administratorius_GaliTurėtiLietuviskusSimbolius()
        {
            var administratorius = new Administratorius
            {
                Vardas = "Ąžuolas",
                Pavarde = "Žemaitis",
                elektroninisPastas = UniqueEmail("lietuviski"),
                prisijungimoID = 1
            };

            int id = InsertAdministratorius(
                administratorius.Vardas,
                administratorius.Pavarde,
                administratorius.elektroninisPastas,
                administratorius.prisijungimoID);

            using var cmd = new MySqlCommand(
                @"SELECT `Vardas`, `Pavardė`
                FROM `administratorius`
                WHERE `Administratorius ID` = @id",
                _conn);

            cmd.Parameters.AddWithValue("@id", id);

            DataTable table = GetAdministratorius(cmd);

            Assert.Single(table.Rows);
            Assert.Equal("Ąžuolas", table.Rows[0]["Vardas"].ToString());
            Assert.Equal("Žemaitis", table.Rows[0]["Pavardė"].ToString());
        }

        [Fact]
        public void Administratorius_LeidziaTusciasNeprivalomasReiksmes()
        {
            string email = UniqueEmail("null");

            using var cmd = new MySqlCommand(
                @"INSERT INTO `administratorius`
                (`Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`)
                VALUES (NULL, NULL, @email, NULL)",
                _conn);

            cmd.Parameters.AddWithValue("@email", email);

            int result = cmd.ExecuteNonQuery();

            Assert.Equal(1, result);

            using var selectCmd = new MySqlCommand(
                @"SELECT `Vardas`, `Pavardė`, `Prisijungimas ID`
                FROM `administratorius`
                WHERE `Elektroninis paštas` = @email",
                _conn);

            selectCmd.Parameters.AddWithValue("@email", email);

            DataTable table = GetAdministratorius(selectCmd);

            Assert.Single(table.Rows);
            Assert.True(table.Rows[0].IsNull("Vardas"));
            Assert.True(table.Rows[0].IsNull("Pavardė"));
            Assert.True(table.Rows[0].IsNull("Prisijungimas ID"));
        }

        [Fact]
        public void Administratorius_NeleidziaTuscioElektroninioPasto()
        {
            using var cmd = new MySqlCommand(
                @"INSERT INTO `administratorius`
                (`Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`)
                VALUES (@vardas, @pavardė, @email, @id)",
                _conn);

            cmd.Parameters.AddWithValue("@vardas", "Jonas");
            cmd.Parameters.AddWithValue("@pavardė", "Jonaitis");
            cmd.Parameters.Add("@email", MySqlDbType.VarChar).Value = DBNull.Value;
            cmd.Parameters.AddWithValue("@id", 1);

            Assert.Throws<MySqlException>(() => cmd.ExecuteNonQuery());
        }

        [Fact]
        public void Administratorius_GaliIsaugotiSavybiuReiksmes()
        {
            var administratorius = new Administratorius();

            administratorius.AdministratoriusID = 10;
            administratorius.Vardas = "Milda";
            administratorius.Pavarde = "Butkiene";
            administratorius.elektroninisPastas = "milda@ais.lt";
            administratorius.prisijungimoID = 1;

            Assert.Equal(10, administratorius.AdministratoriusID);
            Assert.Equal("Milda", administratorius.Vardas);
            Assert.Equal("Butkiene", administratorius.Pavarde);
            Assert.Equal("milda@ais.lt", administratorius.elektroninisPastas);
            Assert.Equal(1, administratorius.prisijungimoID);
        }

        [Fact]
        public void Administratorius_Show_MetodasNeigyvendintas()
        {
            var administratorius = new Administratorius();

            Assert.Throws<NotImplementedException>(
                () => administratorius.Show());
        }

        public DataTable GetAdministratorius(MySqlCommand command)
        {
            command.Connection = _conn;

            MySqlDataAdapter adapter = new MySqlDataAdapter(command);

            DataTable table = new DataTable();

            adapter.Fill(table);

            return table;
        }

        private int InsertAdministratorius(
            string vardas,
            string pavarde,
            string email,
            int prisijungimoID)
        {
            using var cmd = new MySqlCommand(
                @"INSERT INTO `administratorius`
                (`Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`)
                VALUES (@vardas, @pavardė, @email, @id)",
                _conn);

            cmd.Parameters.AddWithValue("@vardas", vardas);
            cmd.Parameters.AddWithValue("@pavardė", pavarde);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@id", prisijungimoID);

            cmd.ExecuteNonQuery();

            return Convert.ToInt32(cmd.LastInsertedId);
        }

        private bool AdministratoriusExists(int id)
        {
            using var cmd = new MySqlCommand(
                @"SELECT COUNT(*) FROM `administratorius`
                WHERE `Administratorius ID` = @id",
                _conn);

            cmd.Parameters.AddWithValue("@id", id);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static string UniqueEmail(string tag)
        {
            return $"{TestEmailPrefix}{tag}.{Guid.NewGuid():N}{TestEmailDomain}";
        }

        public void Cleanup()
        {
            using var cmd = new MySqlCommand(
                @"DELETE FROM `administratorius`
                WHERE `Elektroninis paštas` LIKE @pattern",
                _conn);

            cmd.Parameters.AddWithValue(
                "@pattern",
                $"{TestEmailPrefix}%{TestEmailDomain}");

            cmd.ExecuteNonQuery();
        }

        public void Dispose()
        {
            Cleanup();
            _conn.Dispose();
        }
    }
}
