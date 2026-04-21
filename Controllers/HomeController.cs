using Ejemplo_Elara.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Data;

using Microsoft.AspNetCore.Authorization;

namespace Ejemplo_Elara.Controllers
{
    [Authorize] // Protege todo el controlador con la Cookie
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string search)
        {
            DataTable dt;
            if (!string.IsNullOrEmpty(search))
            {
                dt = EjemploElara_SQL.Buscar_Productos(search);
                ViewBag.SearchTerm = search;
            }
            else
            {
                dt = EjemploElara_SQL.Listar_Productos();
            }

            List<Producto> productos = new List<Producto>();
            foreach (DataRow row in dt.Rows)
            {
                productos.Add(new Producto
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Nombre = row["Nombre"].ToString() ?? "",
                    Precio = Convert.ToDecimal(row["Precio"]),
                    Categoria = row["Categoria"].ToString() ?? ""
                });
            }

            // Mensaje dinámico si no hay resultados
            if (productos.Count == 0 && !string.IsNullOrEmpty(search))
            {
                ViewBag.Message = $"{search} no es un producto";
            }

            return View(productos);
        }

        [HttpPost]
        public IActionResult Create(Producto producto)
        {
            EjemploElara_SQL.Insertar_Producto(producto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Edit(Producto producto)
        {
            EjemploElara_SQL.Actualizar_Producto(producto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            EjemploElara_SQL.Eliminar_Producto(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
