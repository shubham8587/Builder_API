using Npgsql;
using System.Data;

public class DbExecutor : IDbExecutor
{
    private readonly string _connectionString;

    public DbExecutor(IConfiguration config)
    {
        _connectionString =
            config.GetConnectionString("DefaultConnection");
    }

    private NpgsqlCommand CreateCommand(
        NpgsqlConnection conn,
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters)
    {
        var cmd = new NpgsqlCommand(query, conn);
        cmd.CommandType = type;

        if (parameters != null)
            cmd.Parameters.AddRange(parameters.ToArray());

        return cmd;
    }

    // =============================
    // DATATABLE
    // =============================
    public async Task<DataTable> ExecuteDataTableAsync(
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters = null)
    {
        using var conn =
            new NpgsqlConnection(_connectionString);

        await conn.OpenAsync();

        using var cmd =
            CreateCommand(conn, query, type, parameters);

        using var adapter =
            new NpgsqlDataAdapter(cmd);

        DataTable dt = new();
        adapter.Fill(dt);

        return dt;
    }

    // =============================
    // NON QUERY
    // =============================
    public async Task<int> ExecuteNonQueryAsync(
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters = null)
    {
        using var conn =
            new NpgsqlConnection(_connectionString);

        await conn.OpenAsync();

        using var cmd =
            CreateCommand(conn, query, type, parameters);

        return await cmd.ExecuteNonQueryAsync();
    }

    // =============================
    // SCALAR
    // =============================
    public async Task<object> ExecuteScalarAsync(
        string query,
        CommandType type,
        List<NpgsqlParameter> parameters = null)
    {
        using var conn =
            new NpgsqlConnection(_connectionString);

        await conn.OpenAsync();

        using var cmd =
            CreateCommand(conn, query, type, parameters);

        return await cmd.ExecuteScalarAsync();
    }
}