using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class UbicacionesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UbicacionesController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Ubicacion>>(
                "api/ubicaciones");

            return View(lista ?? new List<Ubicacion>());
        }

        // FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Ubicacion());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(Ubicacion ubicacion)
        {
            if (string.IsNullOrWhiteSpace(ubicacion.Nombre))
            {
                ModelState.AddModelError(
                    "Nombre",
                    "El nombre de la ubicación es obligatorio.");

                return View(ubicacion);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/ubicaciones",
                ubicacion);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar la ubicación: " + mensaje);

            return View(ubicacion);
        }

        // FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Ubicacion>>(
                "api/ubicaciones");

            var ubicacion = lista?
                .FirstOrDefault(x => x.IdUbicacion == id);

            if (ubicacion == null)
            {
                return NotFound();
            }

            return View(ubicacion);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Ubicacion ubicacion)
        {
            if (id != ubicacion.IdUbicacion)
            {
                return BadRequest();
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/ubicaciones/{id}",
                ubicacion);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar la ubicación: " + mensaje);

            return View(ubicacion);
        }
    }
}
