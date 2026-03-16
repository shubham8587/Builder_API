using TableAPI.Interface;
using TableAPI.Models;

namespace TableAPI.BAL
{
    public class FormBAL : IFormBAL
    {
        private readonly IFormDAL _dal;

        public FormBAL(IFormDAL dal)
        {
            _dal = dal;
        }

        public async Task<int> CreateForm(FormModel model)
        {
            if (string.IsNullOrWhiteSpace(model.FormName))
                throw new Exception("Form Name Required");

            return await _dal.CreateForm(model);
        }

        public async Task SaveFormLayout(FormLayoutRequest request)
        {
            if (request.FormId <= 0)
                throw new Exception("Invalid Form");

            if (request.Sections == null ||
                !request.Sections.Any())
                throw new Exception("Layout Required");

            await _dal.SaveFormLayout(request);
        }

        public async Task<FormDetailResponse> GetFormById(int formId)
        {
            if (formId <= 0)
                throw new Exception("Invalid Id");

            return await _dal.GetFormById(formId);
        }
    }
}