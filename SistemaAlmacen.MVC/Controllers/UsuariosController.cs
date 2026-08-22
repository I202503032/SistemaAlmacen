using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using System.Net.Http.Json;

namespace SistemaAlmacen.MVC.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UsuariosController(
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
                List<Usuario>>(
                "api/usuarios");

            return View(lista ?? new List<Usuario>());
        }

        // CARGAR ROLES
        private async Task CargarRoles()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var roles = await client.GetFromJsonAsync<
                List<Rol>>(
                "api/roles");

            ViewBag.Roles = roles?
                .Where(r => r.Estado)
                .ToList()
                ?? new List<Rol>();
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarRoles();

            return View(new Usuario());
        }

        // REGISTRAR
        [HttpPost]
        public async Task<IActionResult> Create(
            Usuario usuario)
        {
            if (usuario.IdRol <= 0)
            {
                ModelState.AddModelError(
                    "IdRol",
                    "Debe seleccionar un rol válido.");
            }

            if (!ModelState.IsValid)
            {
                await CargarRoles();
                return View(usuario);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/usuarios",
                usuario);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo registrar el usuario: " + mensaje);

            await CargarRoles();

            return View(usuario);
        }

        // MOSTRAR FORMULARIO DE EDICIÓN
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var lista = await client.GetFromJsonAsync<
                List<Usuario>>(
                "api/usuarios");

            var usuario = lista?
                .FirstOrDefault(x =>
                    x.IdUsuario == id);

            if (usuario == null)
            {
                return NotFound();
            }

            await CargarRoles();

            return View(usuario);
        }

        // ACTUALIZAR
        [HttpPost]
        public async Task<IActionResult> Edit(
            int id,
            Usuario usuario)
        {
            if (id != usuario.IdUsuario)
            {
                return BadRequest();
            }

            if (usuario.IdRol <= 0)
            {
                ModelState.AddModelError(
                    "IdRol",
                    "Debe seleccionar un rol válido.");
            }

            if (!ModelState.IsValid)
            {
                await CargarRoles();
                return View(usuario);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PutAsJsonAsync(
                $"api/usuarios/{id}",
                usuario);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var mensaje =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                "",
                "No se pudo actualizar el usuario: " + mensaje);

            await CargarRoles();

            return View(usuario);
        }
    }
}