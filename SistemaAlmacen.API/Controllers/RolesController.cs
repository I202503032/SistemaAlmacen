using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers;

[ApiController, Route("api/roles")]
public class RolesController(RolRepository repository) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Listar() => Ok(await repository.ListarAsync());
    [HttpPost] public async Task<IActionResult> Registrar(Rol rol) { await repository.RegistrarAsync(rol); return Ok(new { mensaje = "Rol registrado correctamente." }); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Actualizar(int id, Rol rol) { rol.IdRol = id; await repository.ActualizarAsync(rol); return Ok(new { mensaje = "Rol actualizado correctamente." }); }
}
