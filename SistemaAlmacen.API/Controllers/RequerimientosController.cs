using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers;

[ApiController, Route("api/requerimientos")]
public class RequerimientosController(RequerimientoRepository repository) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Listar() => Ok(await repository.ListarAsync());
    [HttpPost] public async Task<IActionResult> Registrar(Requerimiento item) { await repository.RegistrarAsync(item); return Ok(new { mensaje = "Requerimiento registrado correctamente." }); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Actualizar(int id, Requerimiento item) { item.IdRequerimiento = id; await repository.ActualizarAsync(item); return Ok(new { mensaje = "Requerimiento actualizado correctamente." }); }
}
