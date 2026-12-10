using System;
using System.Data;
using MySql.Data.MySqlClient;
using Sistema;
using Xunit;

namespace Sistema.IntegrationTests;

public class StudentasIntegrationTests : IDisposable
{
    private const string ConnectionString = "server=localhost;port=3306;database=ais;username=root;password=;";
    private const string TestEmailPrefix = "integration.test.";
    private const string TestEmailDomain = "@example.com";

    private const int TestUserId = 99950;
    private readonly MySqlConnection _conn;

    public StudentasIntegrationTests()
    {
        _conn = new MySqlConnection(ConnectionString);
        _conn.Open();
        Cleanup();
    }

    [Fact]
    public void InsertStudentas_ValidData_InsertsAndCanBeRetrieved()
    {
        var studentas = new Studentas();
        string email = UniqueEmail("insert");

        bool inserted = studentas.insertStudentas("  Jonas ", " Jonaitis-Kazlauskas ", email.ToUpperInvariant());

        Assert.True(inserted);

        using var cmd = new MySqlCommand(
            "SELECT `Studentas ID`, `Vardas`, `Pavardė`, `Elektroninis paštas` FROM `studentas` WHERE `Elektroninis paštas` = @e",
            _conn);
        cmd.Parameters.Add("@e", MySqlDbType.VarChar).Value = email;

        DataTable table = studentas.getStudentas(cmd);

        Assert.Single(table.Rows);
        DataRow row = table.Rows[0];
        Assert.Equal("Jonas", row["Vardas"].ToString());
        Assert.Equal("Jonaitis-Kazlauskas", row["Pavardė"].ToString());
        Assert.Equal(email, row["Elektroninis paštas"].ToString());
    }

    [Fact]
    public void InsertStudentas_DuplicateEmail_ThrowsInvalidOperationException()
    {
        var studentas = new Studentas();
        string email = UniqueEmail("duplicate");

        Assert.True(studentas.insertStudentas("Aistė", "Petrauskaitė", email));

        Assert.Throws<InvalidOperationException>(() =>
            studentas.insertStudentas("Aistė", "Petrauskaitė", email));
    }

    [Fact]
    public void UpdateStudentas_ExistingStudent_UpdatesFieldsInDatabase()
    {
        var studentas = new Studentas();
        string originalEmail = UniqueEmail("update.before");
        string updatedEmail = UniqueEmail("update.after");

        Assert.True(studentas.insertStudentas("Mantas", "Vaitkus", originalEmail));
        int id = GetStudentIdByEmail(originalEmail);

        bool updated = studentas.updateStudentas(id, "Mantas", "Vaitkus-Naujas", updatedEmail);

        Assert.True(updated);

        using var cmd = new MySqlCommand(
            "SELECT `Pavardė`, `Elektroninis paštas` FROM `studentas` WHERE `Studentas ID` = @id",
            _conn);
        cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = id;

        DataTable table = studentas.getStudentas(cmd);
        Assert.Single(table.Rows);
        Assert.Equal("Vaitkus-Naujas", table.Rows[0]["Pavardė"].ToString());
        Assert.Equal(updatedEmail, table.Rows[0]["Elektroninis paštas"].ToString());
    }

    [Fact]
    public void DeleteStudentas_ExistingStudent_RemovesRecordFromDatabase()
    {
        var studentas = new Studentas();
        string email = UniqueEmail("delete");

        Assert.True(studentas.insertStudentas("Ieva", "Kazlauskienė", email));
        int id = GetStudentIdByEmail(email);

        bool deleted = studentas.deleteStudentas(id);

        Assert.True(deleted);
        Assert.False(StudentasRules.StudentExists(id));
    }

    [Fact]
    public void DeleteStudentas_NonExistentId_ThrowsInvalidOperationException()
    {
        var studentas = new Studentas();

        Assert.Throws<InvalidOperationException>(() => studentas.deleteStudentas(TestUserId));
    }

    public void Dispose()
    {
        Cleanup();
        _conn.Dispose();
    }

    public void Cleanup()
    {
        using var cmd = new MySqlCommand(
            "DELETE FROM `studentas` WHERE `Elektroninis paštas` LIKE @pattern OR `Studentas ID` >= @minId",
            _conn);
        cmd.Parameters.Add("@pattern", MySqlDbType.VarChar).Value = $"{TestEmailPrefix}%{TestEmailDomain}";
        cmd.Parameters.Add("@minId", MySqlDbType.Int32).Value = TestUserId;
        cmd.ExecuteNonQuery();
    }

    private static string UniqueEmail(string tag)
    {
        return $"{TestEmailPrefix}{tag}.{Guid.NewGuid():N}{TestEmailDomain}";
    }

    private int GetStudentIdByEmail(string email)
    {
        using var cmd = new MySqlCommand(
            "SELECT `Studentas ID` FROM `studentas` WHERE `Elektroninis paštas` = @e",
            _conn);
        cmd.Parameters.Add("@e", MySqlDbType.VarChar).Value = email;

        object? result = cmd.ExecuteScalar();
        Assert.NotNull(result);
        return Convert.ToInt32(result);
    }
}