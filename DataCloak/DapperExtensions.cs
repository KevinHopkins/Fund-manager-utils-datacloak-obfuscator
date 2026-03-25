using System.Data;
using Dapper;
using Npgsql;

namespace DataCloak;

public static class DapperExtensions
{
    public static async Task InsertManyAsync<T>(this NpgsqlConnection conn, string tableName, IEnumerable<T> data, NpgsqlTransaction transaction = null)
    {
        var props = typeof(T).GetProperties();

        var columns = string.Join(",", props.Select(p => $"\"{p.Name}\""));
        var parameters = string.Join(",", props.Select(p => $"@{p.Name}"));

        var sql = $"INSERT INTO {tableName} ({columns}) VALUES ({parameters})";

        foreach (var item in data)
        {
            await conn.ExecuteAsync(sql, item, transaction);
        }
    }
}
