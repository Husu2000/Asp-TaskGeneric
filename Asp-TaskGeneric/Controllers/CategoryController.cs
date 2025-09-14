using Microsoft.AspNetCore.Mvc;

namespace Asp_TaskGeneric.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
