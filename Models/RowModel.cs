namespace TableAPI.Models
{
    public class RowModel
    {
        public int ColumnCount { get; set; }
        public int RowOrder { get; set; }

        public List<FieldModel>? Fields { get; set; }
    }
}
