using Microsoft.AspNetCore.Mvc.RazorPages;
using Npgsql;
using System.Data;
using TableAPI.Common;
using TableAPI.Models;

namespace TableAPI.DAL
{
    public class ProductDAL
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProductDAL(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // 🔹 Used for normal API (dynamic grid)
        public List<Dictionary<string, object>> GetProducts()
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            string query = "SELECT * FROM fn_get_products()";

            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            return DbHelper.ToDynamicList(reader);
        }

        public PagedResult GetPagedProducts(int page, int pageSize, string search, string sortColumn, string sortDirection)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT * FROM fn_get_products_paged(@p_page, @p_page_size, @p_search, @p_sort_column, @p_sort_direction)", conn);

            cmd.Parameters.AddWithValue("p_page", page);
            cmd.Parameters.AddWithValue("p_page_size", pageSize);
            cmd.Parameters.AddWithValue("p_search", (object?)search ?? DBNull.Value);
            cmd.Parameters.AddWithValue("p_sort_column", sortColumn);
            cmd.Parameters.AddWithValue("p_sort_direction", sortDirection);

            using var reader = cmd.ExecuteReader();

            var list = new List<Dictionary<string, object>>();
            long totalCount = 0;

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader[i];
                }

                totalCount = reader["total_count"] != DBNull.Value
                    ? Convert.ToInt64(reader["total_count"])
                    : 0;

                list.Add(row);
            }

            return new PagedResult
            {
                Data = list,
                TotalCount = totalCount
            };
        }

        // 🔹 Used for Export (Excel/PDF)
        public DataTable GetProductsForExport()
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            string query = "SELECT * FROM fn_get_products()";

            using var cmd = new NpgsqlCommand(query, conn);
            using var adapter = new NpgsqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }

        public DataTable GetFilteredProducts(string search)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            var query = @"
        SELECT *
        FROM fn_get_products()
        WHERE product_name ILIKE '%' || @search || '%'
           OR category ILIKE '%' || @search || '%'
           OR brand ILIKE '%' || @search || '%'
        ORDER BY id";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@search", search);

            using var adapter = new NpgsqlDataAdapter(cmd);

            var dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }

    }
}