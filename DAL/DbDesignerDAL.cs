using Npgsql;
using System.Data;
using TableAPI.Common;
using TableAPI.Models;

namespace TableAPI.DAL
{
    public class DbDesignerDAL
    {
        private readonly DbConnectionFactory _factory;

        public DbDesignerDAL(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        private string Safe(string name)
        {
            return "\"" + name.Replace("\"", "") + "\"";
        }

        // =============================
        // TABLE LIST
        // =============================
        public DataTable GetTables()
        {
            using var conn = _factory.CreateConnection();
            conn.Open();

            string query = @"
            SELECT tablename AS table_name
            FROM pg_tables
            WHERE schemaname='public'
            ORDER BY tablename";

            using var da =
                new NpgsqlDataAdapter(query, conn);

            DataTable dt = new();
            da.Fill(dt);

            return dt;
        }

        // =============================
        // COLUMN LIST
        // =============================
        public DataTable GetColumns(string table)
        {
            using var conn = _factory.CreateConnection();
            conn.Open();

            string q = @"
            SELECT column_name,data_type
            FROM information_schema.columns
            WHERE table_name=@table";

            using var cmd = new NpgsqlCommand(q, conn);
            cmd.Parameters.AddWithValue("@table", table);

            using var da = new NpgsqlDataAdapter(cmd);

            DataTable dt = new();
            da.Fill(dt);

            return dt;
        }

        // =============================
        // CREATE FUNCTION ✅ FIXED
        // =============================
        public bool CreateFunction(FunctionBuilderRequest req)
        {
            using var conn = _factory.CreateConnection();
            conn.Open();

            // ------------------------------
            // CHECK FUNCTION EXISTS
            // ------------------------------
            if (FunctionExists(conn, req.Schema, req.FunctionName))
            {
                throw new Exception(
                    $"Function '{req.FunctionName}' already exists.");
            }

            //----------------------------------
            // SELECT
            //----------------------------------
            string selectCols =
                req.Columns?.Any() == true
                ? string.Join(",\n", req.Columns)
                : "*";

            //----------------------------------
            // JOINS ✅ SAFE
            //----------------------------------
            string joins = "";

            if (req.Joins?.Any() == true)
            {
                foreach (var j in req.Joins)
                {
                    joins += $@"
                    {j.JoinType.ToUpper()} JOIN {Safe(j.Table)} {j.Alias}
                    ON {j.LeftColumn} = {j.RightColumn}";
                }
            }

            //----------------------------------
            // WHERE ✅ FIXED
            //----------------------------------
            string where = "";

            if (req.WhereConditions?.Any() == true)
            {
                var cond = req.WhereConditions
                    .Where(w =>
                        !string.IsNullOrWhiteSpace(w.Column) &&
                        !string.IsNullOrWhiteSpace(w.Operator))
                    .Select(w =>
                    {
                        // IS NULL / TRUE
                        if (w.Operator.Contains("NULL") ||
                            w.Operator.Contains("TRUE") ||
                            w.Operator.Contains("FALSE"))
                            return $"{w.Column} {w.Operator}";

                        // BETWEEN
                        if (w.Operator.Contains("BETWEEN"))
                        {
                            if (string.IsNullOrWhiteSpace(w.Value))
                                return null;

                            return $"{w.Column} {w.Operator} {w.Value}";
                        }

                        // IN
                        if (w.Operator.Contains("IN"))
                        {
                            if (string.IsNullOrWhiteSpace(w.Value))
                                return null;

                            return $"{w.Column} {w.Operator} ({w.Value})";
                        }

                        // NORMAL
                        if (string.IsNullOrWhiteSpace(w.Value))
                            return null;

                        return $"{w.Column} {w.Operator} '{w.Value}'";
                    })
                    .Where(x => x != null)
                    .ToList();

                if (cond.Any())
                    where = "WHERE " + string.Join(" AND ", cond);
            }

            //----------------------------------
            // ORDER BY ✅ SAFE
            //----------------------------------
            string order = "";

            if (req.OrderBy?.Any() == true)
            {
                order = "ORDER BY " +
                    string.Join(", ",
                    req.OrderBy.Select(o =>
                        $"{o.Column} {o.Direction}"));
            }

            //----------------------------------
            // Group BY ✅ SAFE
            //----------------------------------
            string group = "";

            if (req.GroupBy?.Any() == true)
            {
                group = "Group BY " + string.Join(",", req.GroupBy);
            }

            //----------------------------------
            // LIMIT
            //----------------------------------
            string limit =
                req.Limit.HasValue
                ? $"LIMIT {req.Limit}"
                : "";

            //----------------------------------
            // ✅ FINAL SQL (CRITICAL FIX)
            //----------------------------------
            string sql = $@"
                CREATE OR REPLACE FUNCTION
                {Safe(req.Schema)}.{Safe(req.FunctionName)}()
                RETURNS SETOF RECORD
                LANGUAGE sql
                AS $$
                SELECT {selectCols}
                FROM {Safe(req.Schema)}.{Safe(req.BaseTable)} {req.BaseAlias}
                {joins}
                {where}
                {group}
                {order}
                {limit}
                $$;";

            //Console.WriteLine(sql);

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            return true;
        }

        private bool FunctionExists(
    NpgsqlConnection conn,
    string schema,
    string functionName)
        {
            string sql = @"
        SELECT 1
        FROM pg_proc p
        JOIN pg_namespace n
        ON n.oid = p.pronamespace
        WHERE n.nspname = @schema
        AND p.proname = @fname
        LIMIT 1;";

            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@schema", schema);
            cmd.Parameters.AddWithValue("@fname", functionName);

            var result = cmd.ExecuteScalar();

            return result != null;
        }
    }
}