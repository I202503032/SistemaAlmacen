using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoriasController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Categoria>>(
                "api/categorias");

            return View(lista ?? new List<Categoria>());
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Categoria());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                ModelState.AddModelError(
                    "Nombre",
                    "Debe ingresar el nombre de la categoría.");

                return View(categoria);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var request = new
            {
                nombre = categoria.Nombre,
                descripcion = categoria.Descripcion
            };

            var response = await client.PostAsJsonAsync(
                "api/categorias",
                request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar la categoría: " + mensaje);

            return View(categoria);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Categoria>>(
                "api/categorias");

            var categoria = lista?
                .FirstOrDefault(x =>
                    x.IdCategoria == id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Categoria categoria)
        {
            if (id != categoria.IdCategoria)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                ModelState.AddModelError(
                    "Nombre",
                    "Debe ingresar el nombre de la categoría.");

                return View(categoria);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var request = new
            {
                nombre = categoria.Nombre,
                descripcion = categoria.Descripcion
            };

            var response = await client.PutAsJsonAsync(
                $"api/categorias/{id}",
                request);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar la categoría: " + mensaje);

            return View(categoria);
        }
    }
}