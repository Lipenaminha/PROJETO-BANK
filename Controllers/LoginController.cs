using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjetoBanco.Data;
using ProjetoBanco.Models;
using ProjetoBanco.Controllers;
using Microsoft.EntityFrameworkCore;

namespace ProjetoBanco.Controllers
{

    public class LoginController : Controller
    {
       private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var logins = _context.Logins.Include(l => l.Cliente).ToList();
            return View(logins);
        }


        [HttpPost]
public IActionResult Login([FromBody] Login request)
{
    // 1. Buscar no banco pelo email
    var usuario = _context.Logins
        .Include(l => l.Cliente)
        .FirstOrDefault(l => l.Email == request.Email);

    // 2. Verifica se existe
    if (usuario == null)
    {
        return Unauthorized("Email inválido");
    }

    // 3. Verifica senha
    if (usuario.Senha != request.Senha)
    {
        return Unauthorized("Senha inválida");
    }

    // 4. Sucesso
    return Ok(new
    {
        mensagem = "Login realizado com sucesso",
        cliente = usuario.Cliente.Nome
    });
}

        [HttpPost]
        public IActionResult Create()
        {
            var login = new Login
            {
                Email = Request.Form["Email"],
                Senha = Request.Form["Senha"],
                ClienteId = int.Parse(Request.Form["ClienteId"])
            };
            _context.Logins.Add(login);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
      



}
    }

