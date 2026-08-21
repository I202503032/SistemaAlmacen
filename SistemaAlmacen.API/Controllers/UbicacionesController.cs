using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers
{
    [ApiController]
    [Route("api/ubicaciones")]
    public class UbicacionesController : ControllerBase
    {
        private readonly UbicacionRepository _repository;
        public UbicacionesController(UbicacionRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]public IActionResult Listar()
        {
            var lista = _repository.Listar();
            return Ok(lista);
        }
        [HttpPost]public IActionResult Registrar([FromBody] Ubicacion ubicacion)
        {
            _repository.Registrar(ubicacion);
            return Ok(new
            {
                mensaje = "Ubicación registrada correctamente."
            });
        }
        [HttpPut("{id}")]public IActionResult Actualizar(
            int id,
            [FromBody] Ubicacion ubicacion)
        {
            ubicacion.IdUbicacion = id;
            _repository.Actualizar(ubicacion);
            return Ok(new
            {
                mensaje = "Ubicación actualizada correctamente."
            });
        }
    }
}