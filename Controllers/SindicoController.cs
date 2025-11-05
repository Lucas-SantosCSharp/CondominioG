using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using AttCadastro.Filters;

namespace AttCadastro.Controllers
{
    [AutorizacaoPorCargo("Síndico")]
    public class SindicoController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.NomeUsuario = HttpContext.Session.GetString("NomeUsuario");
            return View();
        }
    }
}
