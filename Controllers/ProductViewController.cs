using Microsoft.AspNetCore.Mvc;

namespace TableAPI.Controllers
{
    public class ProductViewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
