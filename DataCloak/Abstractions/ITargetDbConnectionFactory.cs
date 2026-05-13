namespace DataCloak.Abstractions;

public interface ITargetDbConnectionFactory
{
    Npgsql.NpgsqlConnection CreateConnection();
}