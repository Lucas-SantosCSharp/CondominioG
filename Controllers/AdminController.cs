using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AttCadastro.Filters;

namespace AttCadastro.Controllers
{
    [AutorizacaoPorCargo("Administrador")]
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.NomeUsuario = HttpContext.Session.GetString("NomeUsuario");
            return View();
        }
    }
}
