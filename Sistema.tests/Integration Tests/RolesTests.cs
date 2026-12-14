using System;
using MySql.Data.MySqlClient;
using Sistema;
using Xunit;

namespace Sistema.IntegrationTests;

public class RolesIntegrationTests : IDisposable
{
    private const string ConnectionString = "server=localhost;port=3306;database=ais;username=root;password=;";

    private readonly int TestUserId = Random.Shared.Next(900_000, 999_999);
    private readonly MySqlConnection _conn;

    public RolesIntegrationTests()
    {
        _conn = new MySqlConnection(ConnectionString);
        _conn.Open();
        Cleanup();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void GetRole_UserInAdministratorius_ReturnsAdministratorius()
    {
        InsertRow("administratorius", TestUserId);

        string? role = Roles.GetRole(_conn, TestUserId);

        Assert.Equal("Administratorius", role);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void GetRole_UserInDestytojas_ReturnsDestytojas()
    {
        InsertRow("dėstytojas", TestUserId);

        string? role = Roles.GetRole(_conn, TestUserId);

        Assert.Equal("Dėstytojas", role);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void GetRole_UserInStudentas_ReturnsStudentas()
    {
        InsertRow("studentas", TestUserId);

        string? role = Roles.GetRole(_conn, TestUserId);

        Assert.Equal("Studentas", role);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void GetRole_UserInNoRoleTable_ReturnsNull()
    {
        string? role = Roles.GetRole(_conn, TestUserId);

        Assert.Null(role);
    }

    public void Dispose()
    {
        Cleanup();
        _conn.Dispose();
    }

    private void EnsureParentLoginRow(int id)
    {
        using var cmd = new MySqlCommand(
            "INSERT IGNORE INTO `prisijungimas` (`Prisijungimas ID`, `Vardas`) VALUES (@id, @vardas)",
            _conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@vardas", $"test_user_{id}");
        cmd.ExecuteNonQuery();
    }

    private void InsertRow(string table, int id)
    {
        EnsureParentLoginRow(id);

        if (table == "administratorius")
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO `administratorius` (`Administratorius ID`, `Elektroninis paštas`, `Prisijungimas ID`) " +
                "VALUES (@pk, @email, @id)",
                _conn);
            cmd.Parameters.AddWithValue("@pk", id);
            cmd.Parameters.AddWithValue("@email", $"test_{id}@example.com");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return;
        }

        if (table == "dėstytojas")
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO `dėstytojas` (`Dėstytojas ID`, `Prisijungimas ID`) VALUES (@pk, @id)",
                _conn);
            cmd.Parameters.AddWithValue("@pk", id);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return;
        }

        if (table == "studentas")
        {
            using var cmd = new MySqlCommand(
                "INSERT INTO `studentas` (`Studentas ID`, `Prisijungimas ID`) VALUES (@pk, @id)",
                _conn);
            cmd.Parameters.AddWithValue("@pk", id);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private void Cleanup()
    {
        foreach (string table in new[] { "administratorius", "dėstytojas", "studentas" })
        {
            using var cmd = new MySqlCommand(
                $"DELETE FROM `{table}` WHERE `Prisijungimas ID` = @id",
                _conn);
            cmd.Parameters.AddWithValue("@id", TestUserId);
            cmd.ExecuteNonQuery();
        }

        using var deleteLogin = new MySqlCommand(
            "DELETE FROM `prisijungimas` WHERE `Prisijungimas ID` = @id",
            _conn);
        deleteLogin.Parameters.AddWithValue("@id", TestUserId);
        deleteLogin.ExecuteNonQuery();
    }
    }