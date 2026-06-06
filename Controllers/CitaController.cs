using Microsoft.AspNetCore.Mvc;

namespace Citas_app.Controllers
{
    public class CitaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
