namespace TableAPI.Models
{
    public class PagedResult
    {
        public List<Dictionary<string, object>> Data { get; set; } = new();
        public long TotalCount { get; set; }
    }

}
