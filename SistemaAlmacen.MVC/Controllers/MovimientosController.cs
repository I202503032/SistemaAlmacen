using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class MovimientosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MovimientosController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Movimiento>>(
                "api/movimientos");

            return View(lista ?? new List<Movimiento>());
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Movimiento());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            Movimiento movimiento)
        {
            if (movimiento.IdUsuario <= 0)
            {
                ModelState.AddModelError(
                    "IdUsuario",
                    "Debe ingresar un usuario válido.");

                return View(movimiento);
            }

            if (string.IsNullOrWhiteSpace(movimiento.TipoMovimiento))
            {
                ModelState.AddModelError(
                    "TipoMovimiento",
                    "Debe seleccionar un tipo de movimiento.");

                return View(movimiento);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/movimientos",
                movimiento);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar el movimiento: " + mensaje);

            return View(movimiento);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Movimiento>>(
                "api/movimientos");

            var movimiento = lista?
                .FirstOrDefault(x =>
                    x.IdMovimiento == id);

            if (movimiento == null)
            {
                return NotFound();
            }

            return View(movimiento);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Movimiento movimiento)
        {
            if (id != movimiento.IdMovimiento)
            {
                return BadRequest();
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/movimientos/{id}",
                movimiento);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar el movimiento: " + mensaje);

            return View(movimiento);
        }
    }
}
