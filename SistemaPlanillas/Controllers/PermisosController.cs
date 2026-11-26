using Microsoft.AspNetCore.Mvc;

namespace SistemaPlanillas.Controllers
{
    public class PermisosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}