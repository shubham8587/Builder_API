namespace TableAPI.Models
{
    public class FormLayoutRequest
    {
        public int FormId { get; set; }
        public List<SectionModel> Sections { get; set; }
    }
}
