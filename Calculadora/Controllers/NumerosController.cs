using Microsoft.AspNetCore.Mvc;
using Calculadora.Models;

namespace Calculadora.Controllers
{
    public class NumerosController : Controller
    {
        
        private static Numero Numeral = new Numero { Numero1 = 0 };

        [HttpGet]
        public IActionResult Index()
        {
            return View(Numeral);
        }

        [HttpPost]
        public IActionResult Create(Numero numero)
        {
            Numeral.Numero1 += numero.Numero1;
            
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Subtrair(Numero numero)
        {
            Numeral.Numero1 -= numero.Numero1;

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Enigma(Numero numero)
        {
            Numeral.Numero1 = Numeral.Numero1 * 3 - Numeral.Numero1 / 7 + numero.Numero1 * 4 - numero.Numero1 / 13;

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Zerar()
        {
            Numeral.Numero1 = 0;
            return RedirectToAction("Index");
        }
    }
}
