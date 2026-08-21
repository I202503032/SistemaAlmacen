using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Data;

namespace SistemaAlmacen.API.Controllers;

[ApiController]
[Route("api/prueba-db")]
public class PruebaDbController : ControllerBase
{
    private readonly DbConnectionFactory _connectionFactory;

    public PruebaDbController(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet]
    public async Task<IActionResult> ProbarConexion()
    {
        try
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            return Ok(new
            {
                mensaje = "Conexión exitosa con SQL Server",
                baseDatos = connection.Database,
                servidor = connection.DataSource
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                mensaje = "Error al conectar con SQL Server",
                error = ex.Message
            });
        }
    }
}