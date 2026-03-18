using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjetoBanco.Data;
using ProjetoBanco.Models;

namespace ProjetoBanco.Controllers
{
    public class ContaController : Controller
    {

        private readonly AppDbContext _context;

        public ContaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var contas = _context.Contas.ToList();
            return View(contas);
        }

        [HttpPost]

        public IActionResult Create()
        {
            var conta = new Conta
            {
                Id = int.Parse(Request.Form["Id"]),
                Saldo = decimal.Parse(Request.Form["Saldo"]),
                ClienteId = int.Parse(Request.Form["ClienteId"])
            };
            _context.Contas.Add(conta);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
           
        }

        [HttpPut]
        public IActionResult Update(int id)
        {
            var conta = _context.Contas.FirstOrDefault(c => c.Id == id);
            if (conta == null)
                return NotFound();

            return View(conta);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var conta = _context.Contas.FirstOrDefault(c => c.Id == id);
            if (conta == null)
                return NotFound();

            _context.Contas.Remove(conta);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
