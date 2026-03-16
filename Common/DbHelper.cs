
using Npgsql;
using System.Collections.Generic;

namespace TableAPI.Common
{
    public static class DbHelper
    {
        public static List<Dictionary<string, object>> ToDynamicList(NpgsqlDataReader reader)
        {
            var result = new List<Dictionary<string, object>>();

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row.Add(reader.GetName(i), reader.GetValue(i));
                }

                result.Add(row);
            }

            return result;
        }
    }
}
