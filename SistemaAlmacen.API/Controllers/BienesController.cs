using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers;

[ApiController]
[Route("api/bienes")]
public class BienesController : ControllerBase
{
    private readonly BienRepository _repository;

    public BienesController(BienRepository repository)
    {
        _repository = repository;
    }

    // GET: api/bienes
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var lista = await _repository.ListarAsync();

        return Ok(lista);
    }

    // POST: api/bienes
    [HttpPost]
    public async Task<IActionResult> Registrar(
        [FromBody] Bien bien)
    {
        await _repository.RegistrarAsync(
            bien.Codigo,
            bien.Nombre,
            bien.Descripcion,
            bien.Marca,
            bien.Modelo,
            bien.IdCategoria,
            bien.IdUbicacion,
            bien.Stock,
            bien.Estado);

        return Ok(new
        {
            mensaje = "Bien registrado correctamente."
        });
    }

    // PUT: api/bienes/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] Bien bien)
    {
        bien.IdBien = id;

        await _repository.ActualizarAsync(
            bien.IdBien,
            bien.Codigo,
            bien.Nombre,
            bien.Descripcion,
            bien.Marca,
            bien.Modelo,
            bien.IdCategoria,
            bien.IdUbicacion,
            bien.Stock,
            bien.Estado);

        return Ok(new
        {
            mensaje = "Bien actualizado correctamente."
        });
    }
}