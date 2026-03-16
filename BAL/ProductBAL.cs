using System.Data;
using TableAPI.DAL;
using TableAPI.Models;

namespace TableAPI.BAL
{
    public class ProductBAL
    {
        private readonly ProductDAL _dal;

        public ProductBAL(ProductDAL dal)
        {
            _dal = dal;
        }

        // 🔹 Used for normal API (dynamic grid)
        public List<Dictionary<string, object>> GetProducts()
        {
            return _dal.GetProducts();
        }

        // 🔹 Used for Excel/PDF export
        public DataTable GetProductsForExport()
        {
            return _dal.GetProductsForExport();
        }

        public PagedResult GetPagedProducts(int page, int pageSize, string search, string sortColumn, string sortDirection)
        {
            return _dal.GetPagedProducts(page, pageSize, search, sortColumn, sortDirection);
        }


        public DataTable GetFilteredProducts(string search)
        {
            return _dal.GetFilteredProducts(search);
        }
    }
}