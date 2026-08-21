using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers;

[ApiController, Route("api/usuarios")]
public class UsuariosController(UsuarioRepository repository) : ControllerBase
{
    [HttpGet] public IActionResult Listar() => Ok(repository.Listar());
    [HttpPost] public IActionResult Registrar(Usuario usuario) { repository.Registrar(usuario.Nombre, usuario.Apellido, usuario.UsuarioNombre, usuario.Password, usuario.IdRol); return Ok(new { mensaje = "Usuario registrado correctamente." }); }
    [HttpPut("{id:int}")] public IActionResult Actualizar(int id, Usuario usuario) { repository.Actualizar(id, usuario.Nombre, usuario.Apellido, usuario.UsuarioNombre, usuario.Password, usuario.IdRol, usuario.Estado); return Ok(new { mensaje = "Usuario actualizado correctamente." }); }
}
