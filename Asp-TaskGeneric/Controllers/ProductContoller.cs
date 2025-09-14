using Microsoft.AspNetCore.Mvc;

namespace Asp_TaskGeneric.Controllers
{
    public class ProductContoller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
