using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers
{
    [ApiController]
    [Route("api/detalle-movimientos")]
    public class DetalleMovimientosController : ControllerBase
    {
        private readonly DetalleMovimientoRepository _repository;

        public DetalleMovimientosController(
            DetalleMovimientoRepository repository)
        {
            _repository = repository;
        }

        // GET
        [HttpGet]
        public IActionResult Listar()
        {
            var lista = _repository.Listar();

            return Ok(lista);
        }

        // POST
        [HttpPost]
        public IActionResult Registrar(
            [FromBody] DetalleMovimiento detalle)
        {
            _repository.Registrar(
                detalle.IdMovimiento,
                detalle.IdBien,
                detalle.Cantidad);

            return Ok(new
            {
                mensaje = "Detalle de movimiento registrado correctamente."
            });
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Actualizar(
            int id,
            [FromBody] DetalleMovimiento detalle)
        {
            detalle.IdDetalle = id;

            _repository.Actualizar(
                detalle.IdDetalle,
                detalle.IdMovimiento,
                detalle.IdBien,
                detalle.Cantidad);

            return Ok(new
            {
                mensaje = "Detalle de movimiento actualizado correctamente."
            });
        }
    }
}