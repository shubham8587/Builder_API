using System.Data;
using TableAPI.DAL;
using TableAPI.Models;

namespace TableAPI.BAL
{
    public class DbDesignerBAL
    {
        private readonly DbDesignerDAL _dal;

        public DbDesignerBAL(DbDesignerDAL dal)
        {
            _dal = dal;
        }

        public DataTable GetTables()
            => _dal.GetTables();

        public DataTable GetColumns(string table)
        {
            if (string.IsNullOrWhiteSpace(table))
                throw new Exception("Table required");

            return _dal.GetColumns(table);
        }

        public bool CreateFunction(
            FunctionBuilderRequest req)
        {
            if (string.IsNullOrWhiteSpace(
                req.FunctionName))
                throw new Exception(
                    "Function Name required");

            if (string.IsNullOrWhiteSpace(
                req.BaseTable))
                throw new Exception(
                    "Base Table required");

            if (!req.Columns.Any())
                throw new Exception(
                    "Select columns");

            return _dal.CreateFunction(req);
        }
    }
}