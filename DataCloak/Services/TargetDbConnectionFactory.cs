using DataCloak.Abstractions;
using Npgsql;

namespace DataCloak.Services;

public class TargetDbConnectionFactory : ISourceDbConnectionFactory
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