using Catalogo.Models;
using Microsoft.AspNetCore.Mvc;

namespace Catalogo.Controllers
{
    public class CatalogoController : Controller
    {
        private static List<Item> _items = new()
        {
            new Item {
                Id = 1,
                Titulo = "Madagascar 2",
                Genero = "aventura y plataformas",
                Ano = 2008,
                Consola = "PlayStation 3",
                Descripcion = "Videojuego que trata de minijuegos adaptado al mundo de Madagascar..."
            },
            new Item {
                Id = 2,
                Titulo = "Call of Duty Black Ops III",
                Genero = "FPS",
                Ano = 2015,
                Consola = "PlayStation 4",
                Descripcion = "Videojuego que trata de disparos en primera persona ambientado en un futuro distópico..."
            },
            new Item { /* Datos del videojuego NieR: Automata */ }
        };

        // Lista con filtro opcional por género
        public IActionResult Index(string? genero)
        {
            var resultado = string.IsNullOrEmpty(genero)
                ? _items
                : _items.Where(i => i.Genero == genero).ToList();

            ViewBag.Generos = _items.Select(i => i.Genero).Distinct().ToList();
            ViewBag.GeneroActual = genero;

            return View(resultado);
        }

        // Detalle
        public IActionResult Detalle(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            return item == null ? NotFound() : View(item);
        }

        // Formulario GET
        public IActionResult Agregar()
        {
            return View();
        }

        // Formulario POST
        [HttpPost]
        public IActionResult Agregar(Item item)
        {
            item.Id = _items.Count + 1;
            _items.Add(item);
            return RedirectToAction("Index");
        }
    }
}