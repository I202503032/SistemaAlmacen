using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class BienesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BienesController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Bien>>(
                "api/bienes");

            return View(lista ?? new List<Bien>());
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Bien());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(Bien bien)
        {
            if (bien.Stock < 0)
            {
                ModelState.AddModelError(
                    "Stock",
                    "El stock no puede ser negativo.");

                return View(bien);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/bienes",
                bien);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar el bien: " + mensaje);

            return View(bien);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<List<Bien>>(
                "api/bienes");

            var bien = lista?
                .FirstOrDefault(x => x.IdBien == id);

            if (bien == null)
            {
                return NotFound();
            }

            return View(bien);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Bien bien)
        {
            if (id != bien.IdBien)
            {
                return BadRequest();
            }

            if (bien.Stock < 0)
            {
                ModelState.AddModelError(
                    "Stock",
                    "El stock no puede ser negativo.");

                return View(bien);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/bienes/{id}",
                bien);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar el bien: " + mensaje);

            return View(bien);
        }
    }
}