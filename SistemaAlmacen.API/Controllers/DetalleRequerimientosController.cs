using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.API.Models;
using SistemaAlmacen.API.Repositories;

namespace SistemaAlmacen.API.Controllers
{
    [ApiController]
    [Route("api/detalle-requerimientos")]
    public class DetalleRequerimientosController : ControllerBase
    {
        private readonly DetalleRequerimientoRepository _repository;

        public DetalleRequerimientosController(
            DetalleRequerimientoRepository repository)
        {
            _repository = repository;
        }

        // GET: api/detalle-requerimientos
        [HttpGet]
        public IActionResult Get()
        {
            var lista = _repository.Listar();

            return Ok(lista);
        }

        // GET: api/detalle-requerimientos/requerimiento/{idRequerimiento}
        [HttpGet("requerimiento/{idRequerimiento:int}")]
        public IActionResult GetPorRequerimiento(int idRequerimiento)
        {
            var lista = _repository.Listar();

            var detalles = lista
                .Where(x => x.IdRequerimiento == idRequerimiento)
                .ToList();

            return Ok(detalles);
        }

        // POST: api/detalle-requerimientos
        [HttpPost]
        public IActionResult Post(
            [FromBody] DetalleRequerimiento detalle)
        {
            if (detalle.Cantidad <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "La cantidad debe ser mayor que cero."
                });
            }

            _repository.Registrar(
                detalle.IdRequerimiento,
                detalle.IdBien,
                detalle.Cantidad);

            return Ok(new
            {
                mensaje = "Detalle de requerimiento registrado correctamente."
            });
        }

        // PUT: api/detalle-requerimientos/{id}
        [HttpPut("{id}")]
        public IActionResult Put(
            int id,
            [FromBody] DetalleRequerimiento detalle)
        {
            if (id != detalle.IdDetalleReq)
            {
                return BadRequest(new
                {
                    mensaje = "El ID de la URL no coincide con IdDetalleReq."
                });
            }

            if (detalle.Cantidad <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "La cantidad debe ser mayor que cero."
                });
            }

            _repository.Actualizar(
                detalle.IdDetalleReq,
                detalle.IdRequerimiento,
                detalle.IdBien,
                detalle.Cantidad);

            return Ok(new
            {
                mensaje = "Detalle de requerimiento actualizado correctamente."
            });
        }
    }
}