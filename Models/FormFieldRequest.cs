namespace TableAPI.Models
{
    public class FormFieldRequest
    {
        public int FormId { get; set; }
        public List<FieldModel> Fields { get; set; }
    }
}
