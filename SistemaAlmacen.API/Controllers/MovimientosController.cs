using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers
{
    [ApiController]
    [Route("api/movimientos")]
    public class MovimientosController : ControllerBase
    {
        private readonly MovimientoRepository _repository;
        public MovimientosController(
            MovimientoRepository repository)
        {
            _repository = repository;
        }
        // GET
        [HttpGet]public IActionResult Listar()
        {
            var lista = _repository.Listar();
            return Ok(lista);
        }
        // POST
        [HttpPost]public IActionResult Registrar(
            [FromBody] Movimiento movimiento)
        {
            _repository.Registrar(
                movimiento.TipoMovimiento,
                movimiento.IdUsuario,
                movimiento.Observacion);
            return Ok(new
            {
                mensaje = "Movimiento registrado correctamente."
            });
        }
        // PUT
        [HttpPut("{id}")]public IActionResult Actualizar(
            int id,
            [FromBody] Movimiento movimiento)
        {
            movimiento.IdMovimiento = id;
            _repository.Actualizar(
                movimiento.IdMovimiento,
                movimiento.TipoMovimiento,
                movimiento.IdUsuario,
                movimiento.Observacion);
            return Ok(new
            {
                mensaje = "Movimiento actualizado correctamente."
            });
        }
    }
}