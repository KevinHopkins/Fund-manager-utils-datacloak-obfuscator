using DataCloak.Abstractions;
using Npgsql;

namespace DataCloak.Configuration;

public class TargetDbConnectionFactory : ITargetDbConnectionFactory
{
    private readonly string _connectionString;

    public TargetDbConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}