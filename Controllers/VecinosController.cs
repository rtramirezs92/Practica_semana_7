using Microsoft.AspNetCore.Mvc;
using Practica_semana_7.Data;
using Practica_semana_7.Models;
using System.Diagnostics;

namespace Practica_semana_7.Controllers
{
    public class VecinosController : Controller
    {
        //get
        public IActionResult Index()
        {
            var vecinos = VecinosRepo.ObtenerTodos();
            return View(vecinos);
        }
        public IActionResult Create()
        {
            return View(new Vecino());
        }

        //Post

        [HttpPost]
        public IActionResult Create(Vecino model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            VecinosRepo.Agregar(model);

            TempData["Mensaje"] = $"Vecino: '{model.Nombre}' registrado correctamente";

            return RedirectToAction(nameof(Index));
        }

    }
}
