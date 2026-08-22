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

        // CARGAR USUARIOS
        private async Task<List<Usuario>> ObtenerUsuarios()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var usuarios = await client.GetFromJsonAsync<
                List<Usuario>>(
                "api/usuarios");

            return usuarios?
                .Where(x => x.Estado)
                .ToList()
                ?? new List<Usuario>();
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Usuarios = await ObtenerUsuarios();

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
                    "Debe seleccionar un usuario válido.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Usuarios = await ObtenerUsuarios();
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

            ViewBag.Usuarios = await ObtenerUsuarios();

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

            ViewBag.Usuarios = await ObtenerUsuarios();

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

            if (requerimiento.IdUsuario <= 0)
            {
                ModelState.AddModelError(
                    "IdUsuario",
                    "Debe seleccionar un usuario válido.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Usuarios = await ObtenerUsuarios();
                return View(requerimiento);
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

            ViewBag.Usuarios = await ObtenerUsuarios();

            return View(requerimiento);
        }
    }
}