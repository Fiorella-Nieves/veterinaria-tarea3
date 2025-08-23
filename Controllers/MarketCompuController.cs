
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using clase_4_tarea_3.Models;

namespace clase_4_tarea_3.Controllers;

public class MarketCompuController : Controller
{

    private readonly ILogger<MarketCompuController> _logger;

    public MarketCompuController(ILogger<MarketCompuController> logger)
    {
        _logger = logger;
    }

    //"logger" Es como un recordatorio donde puedes dejar notas sobre lo que sucede en tu aplicación, especialmente si algo sale mal. 


    public IActionResult Index()
    {

        _logger.LogInformation("El método Index fue accedido."); // Ejemplo de uso
        var Instrument = new List<LaptopGamer>
        {
            new LaptopGamer { Nombre = "HP Omen",       Modelo = "15-ek1010la", Precio = 4500.99m },
            new LaptopGamer { Nombre = "Asus ROG Strix", Modelo = "G513QM",     Precio = 5200.50m },
            new LaptopGamer { Nombre = "Lenovo Legion",  Modelo = "5 Pro",      Precio = 4900.00m }
        };


        return View("Index", Instrument);
    }

    public IActionResult Details(string id)
    {
        _logger.LogInformation($"El método Details fue accedido con id: {id}"); // Ejemplo de uso

        var Instrument = new LaptopGamer
        {
            Nombre = "HP Omen",
            Modelo = "15-ek1010la",
            Precio = 4500.99m,
            Stock = 10,
            PaísDeOrigen = "USA"

        };

        return View("Details", Instrument);

    }

}

