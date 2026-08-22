using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class DetalleMovimientosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DetalleMovimientosController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<DetalleMovimiento>>(
                "api/detalle-movimientos");

            return View(lista ?? new List<DetalleMovimiento>());
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new DetalleMovimiento());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            DetalleMovimiento detalle)
        {
            if (detalle.IdMovimiento <= 0)
            {
                ModelState.AddModelError(
                    "IdMovimiento",
                    "Debe ingresar un movimiento válido.");

                return View(detalle);
            }

            if (detalle.IdBien <= 0)
            {
                ModelState.AddModelError(
                    "IdBien",
                    "Debe ingresar un bien válido.");

                return View(detalle);
            }

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError(
                    "Cantidad",
                    "La cantidad debe ser mayor que cero.");

                return View(detalle);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/detalle-movimientos",
                detalle);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar el detalle: " + mensaje);

            return View(detalle);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<DetalleMovimiento>>(
                "api/detalle-movimientos");

            var detalle = lista?
                .FirstOrDefault(x =>
                    x.IdDetalle == id);

            if (detalle == null)
            {
                return NotFound();
            }

            return View(detalle);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            DetalleMovimiento detalle)
        {
            if (id != detalle.IdDetalle)
            {
                return BadRequest();
            }

            if (detalle.IdMovimiento <= 0)
            {
                ModelState.AddModelError(
                    "IdMovimiento",
                    "Debe ingresar un movimiento válido.");

                return View(detalle);
            }

            if (detalle.IdBien <= 0)
            {
                ModelState.AddModelError(
                    "IdBien",
                    "Debe ingresar un bien válido.");

                return View(detalle);
            }

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError(
                    "Cantidad",
                    "La cantidad debe ser mayor que cero.");

                return View(detalle);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/detalle-movimientos/{id}",
                detalle);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar el detalle: " + mensaje);

            return View(detalle);
        }
    }
}