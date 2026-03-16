namespace TableAPI.Models
{
    public class FieldModel
    {
        public int FieldId { get; set; }

        public string Label { get; set; }

        public string FieldType { get; set; }

        public string Placeholder { get; set; }

        public bool IsRequired { get; set; }

        public int FieldOrder { get; set; }

        public List<string>? Options { get; set; }

        public Dictionary<string, object>? Validations { get; set; }
    }
}