namespace DataCloak.Abstractions;

public interface ISourceDbConnectionFactory
{
    Npgsql.NpgsqlConnection CreateConnection();
}