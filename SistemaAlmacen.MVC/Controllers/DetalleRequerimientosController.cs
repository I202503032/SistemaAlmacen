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
        // LISTAR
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
public IActionResult Create(int? idRequerimiento)
{
    var detalle = new DetalleRequerimiento();

    if (idRequerimiento.HasValue)
    {
        detalle.IdRequerimiento = idRequerimiento.Value;
    }
    return View(detalle);
}

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            DetalleRequerimiento detalle)
        {
            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError(
                    "Cantidad",
                    "La cantidad debe ser mayor que cero.");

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
        new { idRequerimiento = detalle.IdRequerimiento });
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

            var lista = await client.GetFromJsonAsync<
                List<DetalleRequerimiento>>(
                "api/detalle-requerimientos");

            var detalle = lista?
                .FirstOrDefault(x => x.IdDetalleReq == id);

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
            DetalleRequerimiento detalle)
        {
            if (id != detalle.IdDetalleReq)
            {
                return BadRequest();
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
                $"api/detalle-requerimientos/{id}",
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