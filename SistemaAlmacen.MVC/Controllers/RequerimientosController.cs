using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class RequerimientosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RequerimientosController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<
                List<Requerimiento>>(
                "api/requerimientos");

            return View(lista ?? new List<Requerimiento>());
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Requerimiento());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            Requerimiento requerimiento)
        {
            if (requerimiento.IdUsuario <= 0)
            {
                ModelState.AddModelError(
                    "IdUsuario",
                    "Debe ingresar un usuario válido.");

                return View(requerimiento);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/requerimientos",
                requerimiento);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar el requerimiento: " + mensaje);

            return View(requerimiento);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<
                List<Requerimiento>>(
                "api/requerimientos");

            var requerimiento = lista?
                .FirstOrDefault(x =>
                    x.IdRequerimiento == id);

            if (requerimiento == null)
            {
                return NotFound();
            }

            return View(requerimiento);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Requerimiento requerimiento)
        {
            if (id != requerimiento.IdRequerimiento)
            {
                return BadRequest();
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/requerimientos/{id}",
                requerimiento);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar el requerimiento: " + mensaje);

            return View(requerimiento);
        }
    }
}