using TableAPI.Models;

namespace TableAPI.Interface
{
    public interface IFormBAL
    {
        Task<int> CreateForm(FormModel model);

        Task SaveFormLayout(FormLayoutRequest request);

        Task<FormDetailResponse> GetFormById(int formId);
    }
}
