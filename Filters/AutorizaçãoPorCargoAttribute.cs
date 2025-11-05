using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace AttCadastro.Filters
{
    public class AutorizacaoPorCargoAttribute : ActionFilterAttribute
    {
        private readonly string _cargoPermitido;

        public AutorizacaoPorCargoAttribute(string cargoPermitido)
        {
            _cargoPermitido = cargoPermitido.ToLower();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var cargo = context.HttpContext.Session.GetString("CargoUsuario");

            if (string.IsNullOrEmpty(cargo) || cargo.ToLower() != _cargoPermitido)
            {
                context.Result = new RedirectToActionResult("Login", "Conta", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
