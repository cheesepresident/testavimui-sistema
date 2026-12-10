using System;
using System.Data;
using MySql.Data.MySqlClient;
using Xunit;

namespace Sistema.IntegrationTests
{
    public class PazymysTests : IDisposable
    {
        internal MY_DB Db { get; } = new MY_DB();
        private readonly Pazymys _pazymys = new Pazymys();

        private readonly int _prisijungimasId;
        private readonly int _destytojasId;
        private readonly int _dalykasId;
        private readonly int _studentasId;

        public PazymysTests()
        {
            _destytojasId = InsertAndGetId(
                "INSERT INTO `dėstytojas` (`Vardas`, `Pavardė`) VALUES ('Test', @pav); SELECT LAST_INSERT_ID();",
                cmd => cmd.Parameters.Add("@pav", MySqlDbType.VarChar).Value = $"Dest_{Guid.NewGuid():N}");

            _dalykasId = InsertAndGetId(
                "INSERT INTO `dalykas` (`Pavadinimas`, `Dėstytojas ID`) VALUES (@pav, @did); SELECT LAST_INSERT_ID();",
                cmd =>
                {
                    cmd.Parameters.Add("@pav", MySqlDbType.VarChar).Value = $"Dal_{Guid.NewGuid():N}";
                    cmd.Parameters.Add("@did", MySqlDbType.Int32).Value = _destytojasId;
                });

            _prisijungimasId = InsertAndGetId(
                "INSERT INTO `prisijungimas` (`Vardas`, `Slaptažodis`, `Role`) VALUES (@vardas, 'TestPass123!', 'Studentas'); SELECT LAST_INSERT_ID();",
                cmd => cmd.Parameters.Add("@vardas", MySqlDbType.VarChar).Value = $"test_{Guid.NewGuid():N}");

            _studentasId = InsertAndGetId(
                "INSERT INTO `studentas` (`Vardas`, `Pavardė`, `Elektroninis paštas`, `Prisijungimas ID`) VALUES ('Test', @pav, @email, @pid); SELECT LAST_INSERT_ID();",
                cmd =>
                {
                    string token = Guid.NewGuid().ToString("N");
                    cmd.Parameters.Add("@pav", MySqlDbType.VarChar).Value = $"Stud_{token}";
                    cmd.Parameters.Add("@email", MySqlDbType.VarChar).Value = $"test_{token}@stud.ais.lt";
                    cmd.Parameters.Add("@pid", MySqlDbType.Int32).Value = _prisijungimasId;
                });
        }

        public void Dispose()
        {
            Exec("DELETE FROM `pažymys` WHERE `Studentas ID` = @sid AND `Dalykas ID` = @did",
                cmd =>
                {
                    cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = _studentasId;
                    cmd.Parameters.Add("@did", MySqlDbType.Int32).Value = _dalykasId;
                });

            Exec("DELETE FROM `dalykas` WHERE `Dalykas ID` = @id",
                cmd => cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = _dalykasId);

            Exec("DELETE FROM `dėstytojas` WHERE `Dėstytojas ID` = @id",
                cmd => cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = _destytojasId);

            Exec("DELETE FROM `studentas` WHERE `Studentas ID` = @id",
                cmd => cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = _studentasId);

            Exec("DELETE FROM `prisijungimas` WHERE `Prisijungimas ID` = @id",
                cmd => cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = _prisijungimasId);
        }

        private void Exec(string sql, Action<MySqlCommand> bind)
        {
            using var cmd = new MySqlCommand(sql, Db.getConnection);
            bind(cmd);
            Db.openConnection();
            try { cmd.ExecuteNonQuery(); }
            finally { Db.closeConnection(); }
        }

        private int InsertAndGetId(string sql, Action<MySqlCommand> bind)
        {
            using var cmd = new MySqlCommand(sql, Db.getConnection);
            bind(cmd);
            Db.openConnection();
            try { return Convert.ToInt32(cmd.ExecuteScalar()); }
            finally { Db.closeConnection(); }
        }

        private DataTable GetGrades()
        {
            var cmd = new MySqlCommand(
                "SELECT `Dėstytojo įvestas pažymys` FROM `pažymys` " +
                "WHERE `Studentas ID` = @sid AND `Dalykas ID` = @did " +
                "ORDER BY CAST(`Dėstytojo įvestas pažymys` AS SIGNED) ASC");
            cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = _studentasId;
            cmd.Parameters.Add("@did", MySqlDbType.Int32).Value = _dalykasId;
            return _pazymys.GetPazymiai(cmd);
        }

        [Fact]
        public void InsertPazymys_ValidData_InsertsRow()
        {
            Assert.True(_pazymys.InsertPazymys(_studentasId, _dalykasId, 9));

            var rows = GetGrades();
            Assert.Single(rows.Rows);
            Assert.Equal(9, Convert.ToInt32(rows.Rows[0]["Dėstytojo įvestas pažymys"]));
        }

        [Fact]
        public void GetPazymiai_MultipleGrades_ReturnsAll()
        {
            Assert.True(_pazymys.InsertPazymys(_studentasId, _dalykasId, 7));
            Assert.True(_pazymys.InsertPazymys(_studentasId, _dalykasId, 10));

            var rows = GetGrades();
            Assert.Equal(2, rows.Rows.Count);
            Assert.Equal(7, Convert.ToInt32(rows.Rows[0]["Dėstytojo įvestas pažymys"]));
            Assert.Equal(10, Convert.ToInt32(rows.Rows[1]["Dėstytojo įvestas pažymys"]));
        }

        [Fact]
        public void DeletePazymys_ExistingRow_DeletesOnlyOne()
        {
            Assert.True(_pazymys.InsertPazymys(_studentasId, _dalykasId, 8));
            Assert.True(_pazymys.InsertPazymys(_studentasId, _dalykasId, 8));

            Assert.True(_pazymys.DeletePazymys(_studentasId, _dalykasId, 8));
            Assert.Single(GetGrades().Rows);
        }

        [Fact]
        public void DeletePazymys_MissingRow_ReturnsFalse()
        {
            Assert.False(_pazymys.DeletePazymys(_studentasId, _dalykasId, 5));
        }
    }
}