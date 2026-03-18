using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjetoBanco.Data;
using ProjetoBanco.Models;

namespace ProjetoBanco.Controllers
{
    public class ClienteController : Controller
    {

            public readonly AppDbContext _context;
    
            public ClienteController(AppDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public IActionResult Index()
            {
                var clientes = _context.Clientes.ToList();
                return View(clientes);
            }

            [HttpPost]
            public IActionResult Create()
            {
                var cliente = new Cliente
                {
                    Nome = Request.Form["Nome"],
                    Sobrenome = Request.Form["Sobrenome"],
                    DataNascimento = DateTime.Parse(Request.Form["DataNascimento"]),
                    Cpf = Request.Form["Cpf"]
                };
                _context.Clientes.Add(cliente);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            [HttpPut]
            public IActionResult Update(int id)
        {
            var cliente = _context.Clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
                return NotFound();

            return View(cliente);
        }
        
[HttpGet]
public IActionResult Delete(int id)
{
    var cliente = _context.Clientes.FirstOrDefault(c => c.Id == id);

    if (cliente == null)
        return NotFound();

    return View(cliente);
}

// POST: Cliente/Delete/5
[HttpPost]
public IActionResult DeleteConfirmed(int id)
{
    var cliente = _context.Clientes.FirstOrDefault(c => c.Id == id);

    if (cliente == null)
        return NotFound();

    _context.Clientes.Remove(cliente);
    _context.SaveChanges();

    return RedirectToAction(nameof(Index));
}
    }
}