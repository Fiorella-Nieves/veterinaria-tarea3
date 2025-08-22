using Microsoft.AspNetCore.Mvc;
using clase_4_tarea_3.Models;

namespace clase_4_tarea_3.Controllers
{
     public class MascotaController : Controller
    {
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registrar(Mascota mascota)
        {
            if (ModelState.IsValid)
            {
                // Aquí puedes guardar la mascota en la base de datos
                ViewBag.Mensaje = "Mascota registrada exitosamente.";
                return View();
            }
            return View(mascota);
        }
    }
}