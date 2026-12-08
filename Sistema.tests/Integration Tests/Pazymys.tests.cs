using System;
using System.Data;
using MySql.Data.MySqlClient;
using Xunit;

namespace Sistema.IntegrationTests
{
    public class PazymysTests : IDisposable
    {
        // Replace with valid seed IDs from your test database if foreign keys apply
        private const int TestStudentasId = 999001;
        private const int TestDalykasId = 999001;

        internal MY_DB Db { get; } = new MY_DB();
        private readonly Pazymys _pazymys;

        public PazymysTests()
        {
            Cleanup();
            _pazymys = new Pazymys();
        }

        private void Cleanup()
        {
            using var cmd = new MySqlCommand(
                "DELETE FROM `pažymys` WHERE `Studentas ID` = @studentasId AND `Dalykas ID` = @dalykasId",
                Db.getConnection);

            cmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = TestStudentasId;
            cmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = TestDalykasId;

            Db.openConnection();
            cmd.ExecuteNonQuery();
            Db.closeConnection();
        }

        public void Dispose()
        {
            Cleanup();
        }

        [Fact]
        public void InsertPazymys_ValidData_InsertsRowAndReturnsTrue()
        {
            try
            {
                bool inserted = _pazymys.InsertPazymys(
                    TestStudentasId,
                    TestDalykasId,
                    9);

                Assert.True(inserted);

                var selectCmd = new MySqlCommand(
                    "SELECT `Dėstytojo įvestas pažymys`, `Dalykas ID`, `Studentas ID` " +
                    "FROM `pažymys` " +
                    "WHERE `Studentas ID` = @studentasId AND `Dalykas ID` = @dalykasId");
                selectCmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = TestStudentasId;
                selectCmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = TestDalykasId;

                DataTable rows = _pazymys.GetPazymiai(selectCmd);

                Assert.Single(rows.Rows);
                Assert.Equal(9, Convert.ToInt32(rows.Rows[0]["Dėstytojo įvestas pažymys"]));
                Assert.Equal(TestDalykasId, Convert.ToInt32(rows.Rows[0]["Dalykas ID"]));
                Assert.Equal(TestStudentasId, Convert.ToInt32(rows.Rows[0]["Studentas ID"]));
            }
            finally
            {
                Cleanup();
            }
        }

        [Fact]
        public void GetPazymiai_MultipleGradesForStudent_ReturnsExpectedRows()
        {
            try
            {
                Assert.True(_pazymys.InsertPazymys(TestStudentasId, TestDalykasId, 7));
                Assert.True(_pazymys.InsertPazymys(TestStudentasId, TestDalykasId, 10));

                var selectCmd = new MySqlCommand(
                    "SELECT `Dėstytojo įvestas pažymys` " +
                    "FROM `pažymys` " +
                    "WHERE `Studentas ID` = @studentasId AND `Dalykas ID` = @dalykasId " +
                    "ORDER BY `Dėstytojo įvestas pažymys` ASC");
                selectCmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = TestStudentasId;
                selectCmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = TestDalykasId;

                DataTable result = _pazymys.GetPazymiai(selectCmd);

                Assert.Equal(2, result.Rows.Count);
                Assert.Equal(7, Convert.ToInt32(result.Rows[0]["Dėstytojo įvestas pažymys"]));
                Assert.Equal(10, Convert.ToInt32(result.Rows[1]["Dėstytojo įvestas pažymys"]));
            }
            finally
            {
                Cleanup();
            }
        }

        [Fact]
        public void DeletePazymys_ExistingRowWithLimitOne_DeletesOnlyOneMatchingRow()
        {
            try
            {
                Assert.True(_pazymys.InsertPazymys(TestStudentasId, TestDalykasId, 8));
                Assert.True(_pazymys.InsertPazymys(TestStudentasId, TestDalykasId, 8));

                bool deleted = _pazymys.DeletePazymys(TestStudentasId, TestDalykasId, 8);
                Assert.True(deleted);

                var selectCmd = new MySqlCommand(
                    "SELECT `Dėstytojo įvestas pažymys` " +
                    "FROM `pažymys` " +
                    "WHERE `Studentas ID` = @studentasId AND `Dalykas ID` = @dalykasId");
                selectCmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = TestStudentasId;
                selectCmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = TestDalykasId;

                DataTable remaining = _pazymys.GetPazymiai(selectCmd);
                Assert.Single(remaining.Rows);
            }
            finally
            {
                Cleanup();
            }
        }

        [Fact]
        public void DeletePazymys_NonExistentRow_ReturnsFalse()
        {
            bool deleted = _pazymys.DeletePazymys(TestStudentasId, TestDalykasId, 5);
            Assert.False(deleted);
        }
    }
}