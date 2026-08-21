using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;
using System.Data;

namespace SistemaAlmacen.API.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(DbConnectionFactory connectionFactory) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        using var conexion = connectionFactory.CreateConnection();
        using var comando = new SqlCommand("sp_LoginUsuario", conexion) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.AddWithValue("@Usuario", request.Usuario); comando.Parameters.AddWithValue("@Password", request.Password);
        await conexion.OpenAsync(); using var lector = await comando.ExecuteReaderAsync();
        if (!await lector.ReadAsync()) return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
        return Ok(new { idUsuario = lector.GetInt32(0), nombre = lector.GetString(1), apellido = lector.GetString(2), usuario = lector.GetString(3), idRol = lector.GetInt32(4), rol = lector.GetString(5) });
    }
}
