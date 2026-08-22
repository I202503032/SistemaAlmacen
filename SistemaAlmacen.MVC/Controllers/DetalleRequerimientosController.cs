using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class DetalleRequerimientosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DetalleRequerimientosController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // CARGAR BIENES
        private async Task CargarBienes()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var bienes = await client.GetFromJsonAsync<List<Bien>>(
                "api/bienes");

            ViewBag.Bienes = bienes ?? new List<Bien>();
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index(int? idRequerimiento)
        {
            var client = _httpClientFactory.CreateClient("Api");

            string url;

            if (idRequerimiento.HasValue)
            {
                url = $"api/detalle-requerimientos/requerimiento/{idRequerimiento.Value}";
            }
            else
            {
                url = "api/detalle-requerimientos";
            }

            var lista = await client.GetFromJsonAsync<
                List<DetalleRequerimiento>>(url);

            ViewBag.IdRequerimiento = idRequerimiento;

            return View(lista ?? new List<DetalleRequerimiento>());
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public async Task<IActionResult> Create(int? idRequerimiento)
        {
            var detalle = new DetalleRequerimiento();

            if (idRequerimiento.HasValue)
            {
                detalle.IdRequerimiento = idRequerimiento.Value;
            }

            await CargarBienes();

            return View(detalle);
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            DetalleRequerimiento detalle)
        {
            if (detalle.IdBien <= 0)
            {
                ModelState.AddModelError(
                    "IdBien",
                    "Debe seleccionar un bien.");
            }

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError(
                    "Cantidad",
                    "La cantidad debe ser mayor que cero.");
            }

            if (!ModelState.IsValid)
            {
                await CargarBienes();
                return View(detalle);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/detalle-requerimientos",
                detalle);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    nameof(Index),
                    new
                    {
                        idRequerimiento = detalle.IdRequerimiento
                    });
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar el detalle: " + mensaje);

            await CargarBienes();

            return View(detalle);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<
                List<DetalleRequerimiento>>(
                "api/detalle-requerimientos");

            var detalle = lista?
                .FirstOrDefault(x => x.IdDetalleReq == id);

            if (detalle == null)
            {
                return NotFound();
            }

            // Cargar bienes para el ComboBox
            await CargarBienes();

            return View(detalle);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            DetalleRequerimiento detalle)
        {
            if (id != detalle.IdDetalleReq)
            {
                return BadRequest();
            }

            if (detalle.IdBien <= 0)
            {
                ModelState.AddModelError(
                    "IdBien",
                    "Debe seleccionar un bien.");
            }

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError(
                    "Cantidad",
                    "La cantidad debe ser mayor que cero.");
            }

            if (!ModelState.IsValid)
            {
                await CargarBienes();
                return View(detalle);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/detalle-requerimientos/{id}",
                detalle);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    nameof(Index),
                    new
                    {
                        idRequerimiento = detalle.IdRequerimiento
                    });
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar el detalle: " + mensaje);

            await CargarBienes();

            return View(detalle);
        }
    }
}