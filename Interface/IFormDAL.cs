using TableAPI.Models;

namespace TableAPI.Interface
{
    public interface IFormDAL
    {
        Task<int> CreateForm(FormModel model);

        Task SaveFormLayout(FormLayoutRequest request);

        Task<FormDetailResponse> GetFormById(int formId);
    }
}
