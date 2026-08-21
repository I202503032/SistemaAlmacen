using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaRepository _repository;
    public CategoriasController(CategoriaRepository repository)
    {
        _repository = repository;
    }
    // GET: api/categorias
    [HttpGet]public async Task<IActionResult> Listar()
    {
        var categorias = await _repository.ListarAsync();

        return Ok(categorias);
    }
    // POST: api/categorias
    [HttpPost]public async Task<IActionResult> Registrar(
        [FromBody] CategoriaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre de la categoría es obligatorio."
            });
        }
        await _repository.RegistrarAsync(
            request.Nombre,
            request.Descripcion);
        return Ok(new
        {
            mensaje = "Categoría registrada correctamente."
        });
    }
    // PUT: api/categorias/1
    [HttpPut("{id}")]public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] CategoriaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return BadRequest(new
            {
                mensaje = "El nombre de la categoría es obligatorio."
            });
        }
        await _repository.ActualizarAsync(
            id,
            request.Nombre,
            request.Descripcion);
        return Ok(new
        {
            mensaje = "Categoría actualizada correctamente."
        });
    }
}