namespace TableAPI.Models
{
    public class FormDetailResponse
    {
        public int FormId { get; set; }
        public string FormName { get; set; }
        public string Description { get; set; }

        public List<SectionModel> Sections { get; set; }
    }
}
