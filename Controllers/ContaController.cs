using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using AttCadastro.Context;
using AttCadastro.Models;
using AttCadastro.Utils;

namespace AttCadastro.Controllers
{
    public class ContaController : Controller
    {
        private readonly AgendaContext _context;

        public ContaController(AgendaContext context)
        {
            _context = context;
        }

        // Exibe o formulário de login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Exibe o formulário de cadastro
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        // Logout limpa a sessão e redireciona pro login
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Conta");
        }

        // Cadastro de usuário
        [HttpPost]
        public IActionResult Registrar(Pessoa pessoa)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(pessoa.Cargo))
                    pessoa.Cargo = "Morador";

                // Gera hash da senha
                pessoa.Senha = Criptografia.GerarHashSha256(pessoa.Senha);

                _context.Pessoas.Add(pessoa);
                _context.SaveChanges();

                return RedirectToAction("Login", "Conta");
            }

            return View(pessoa);
        }

        // Login
        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            string senhaHashDigitada = Criptografia.GerarHashSha256(senha);

            var pessoa = _context.Pessoas
                .FirstOrDefault(p => p.Email == email && p.Senha == senhaHashDigitada);

            if (pessoa != null)
            {
                HttpContext.Session.SetString("CargoUsuario", pessoa.Cargo.Trim());
                HttpContext.Session.SetString("NomeUsuario", pessoa.Nome);
                HttpContext.Session.SetString("EmailUsuario", pessoa.Email);

                // Redireciona automaticamente conforme o cargo
                return RedirectToAction("RedirecionarPorCargo", "Conta");
            }

            ViewBag.Erro = "Credenciais inválidas. Verifique seu email e senha.";
            return View();
        }

        // Redireciona o usuário para o painel correto conforme o cargo
        public IActionResult RedirecionarPorCargo()
        {
            var cargo = HttpContext.Session.GetString("CargoUsuario");

            if (string.IsNullOrEmpty(cargo))
                return RedirectToAction("Login", "Conta");

            cargo = cargo.Trim().ToLower();

            switch (cargo)
            {
                case "administrador":
                    return RedirectToAction("Dashboard", "Admin");

                case "síndico":
                case "sindico":
                    return RedirectToAction("Dashboard", "Sindico");

                case "morador":
                case "inquilino":
                    return RedirectToAction("Dashboard", "Morador");

                default:
                    return RedirectToAction("Login", "Conta");
            }
        }
    }
}
