using DataCloak.Abstractions;
using Npgsql;

namespace DataCloak.Configuration;

public class SourceDbConnectionFactory : ISourceDbConnectionFactory
{
    private readonly string _connectionString;

    public SourceDbConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}