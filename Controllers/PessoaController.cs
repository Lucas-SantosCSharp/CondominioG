using Microsoft.AspNetCore.Mvc;
using AttCadastro.Context;
using AttCadastro.Models;
using System.Linq;
using AttCadastro.Context;
using AttCadastro.Models;

namespace CadastroAt.Controllers
{
    public class PessoaController : Controller
    {
        private readonly AgendaContext _context;

        public PessoaController(AgendaContext context)
        {
            _context = context;
        }

        public IActionResult Index()
    {
        // 1. Obtém o Cargo da sessão
        string cargo = HttpContext.Session.GetString("CargoUsuario");

        // 2. Se não houver cargo na sessão, redireciona para o login
        if (string.IsNullOrEmpty(cargo))
        {
            // Substitua "Conta" pelo nome real do seu Controller de Login
            return RedirectToAction("Login", "Conta"); 
        }
        
        ViewBag.Cargo = cargo; // Envia o cargo para a View, se precisar

        // 3. LÓGICA DE AUTORIZAÇÃO POR PERFIL
        if (cargo == "Morador")
        {
            // Moradores: Acesso restrito (ex: ver apenas a si mesmo ou dados limitados)
            string emailUsuario = HttpContext.Session.GetString("EmailUsuario"); // Presume que você salvou o email no Login
            var listaPessoas = _context.Pessoas.Where(p => p.Email == emailUsuario).ToList();
            ViewBag.Mensagem = "Você tem acesso restrito (Morador).";
            return View(listaPessoas);
        }
        else if (cargo == "Sindico" || cargo == "Administrador")
        {
            // Síndicos e Administradores: Acesso total (ver todos os registros)
            var listaPessoas = _context.Pessoas.ToList();
            ViewBag.Mensagem = $"Acesso total como {cargo}.";
            return View(listaPessoas);
        }
        else
        {
            // Perfil na sessão é inválido
            return RedirectToAction("Login", "Conta");
        }
    }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(Pessoa pessoa)
        {
            if (ModelState.IsValid)
            {
                _context.Pessoas.Add(pessoa);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(pessoa);
        }
        public IActionResult Deletar(int id)
        {
            var pessoa = _context.Pessoas.Find(id);
            if (pessoa != null)
            {
                _context.Pessoas.Remove(pessoa);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string senha)
    {
        // 1. Busca a pessoa no DB (aqui você já usa o campo Senha)
        var pessoa = _context.Pessoas.FirstOrDefault(p => p.Email == email && p.Senha == senha);

        if (pessoa != null)
        {
            // 2. ⭐️ ARMAZENA O CARGO E NOME NA SESSÃO
            HttpContext.Session.SetString("CargoUsuario", pessoa.Cargo);
            HttpContext.Session.SetString("NomeUsuario", pessoa.Nome);
            
            // Redireciona para a página principal
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Erro = "Credenciais inválidas.";
        return View();
    }
    }
}