using Microsoft.AspNetCore.Mvc;

namespace Citas_app.Controllers
{
    public class PacienteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
