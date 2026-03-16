namespace TableAPI.Models
{
    public class SectionModel
    {
        public string? Title { get; set; }
        public int SectionOrder { get; set; }

        public List<RowModel>? Rows { get; set; }
    }
}
