using System;
using MySql.Data.MySqlClient;
using Sistema;
using Xunit;

namespace Sistema.IntegrationTests;

public class StudentasIntegrationTests : IDisposable
{
    private const string ConnectionString = "server=localhost;port=3306;database=ais;username=root;password=;";

    private const int TestUserId = 99950;
    private readonly MySqlConnection _conn;

    public StudentasIntegrationTests()
    {
        _conn = new MySqlConnection(ConnectionString);
        _conn.Open();
        Cleanup();
    }

  
 
    public void Dispose()
    {
        Cleanup();
        _conn.Dispose();
    }
    public void Cleanup()
    {
        
    }
    }
