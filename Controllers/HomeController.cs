using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace AttCadastro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var cargo = HttpContext.Session.GetString("CargoUsuario");

            if (!string.IsNullOrEmpty(cargo))
                return RedirectToAction("RedirecionarPorCargo", "Conta");

            return RedirectToAction("Login", "Conta");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
