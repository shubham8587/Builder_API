using Npgsql;
using System.Data;

public interface IDbExecutor
{
    Task<DataTable> ExecuteDataTableAsync(
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters = null);

    Task<int> ExecuteNonQueryAsync(
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters = null);

    Task<object> ExecuteScalarAsync(
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters = null);
}