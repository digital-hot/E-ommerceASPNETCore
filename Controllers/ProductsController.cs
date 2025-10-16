using Microsoft.AspNetCore.Mvc;

namespace EСommerceASPNETCore.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
