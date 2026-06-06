using Microsoft.AspNetCore.Mvc;

namespace Citas_app.Controllers
{
    public class MedicoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
