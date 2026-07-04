using Microsoft.AspNetCore.Mvc;
using Veterinaria.Models;
using Veterinaria.DTOs;

namespace Veterinaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioController : ControllerBase
    {
        private readonly VeterinariaContext _context;

        public ServicioController(VeterinariaContext context)
        {
            _context = context;
        }

        // GET: api/Servicio
        [HttpGet]
        public IActionResult Get()
        {
            var servicios = _context.Servicios
                .Select(s => new ServicioDTO
                {
                    IdServicio = s.IdServicio,
                    NombreServicio = s.NombreServicio,
                    Precio = s.Precio,
                    DuracionMinutos = s.DuracionMinutos
                })
                .ToList();

            return Ok(servicios);
        }

        // GET por id
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var servicio = _context.Servicios.Find(id);

            if (servicio == null)
                return NotFound("Servicio no encontrado");

            return Ok(servicio);
        }

        // POST
        [HttpPost]
        public IActionResult Post([FromBody] CrearServicioDTO dto)
        {
            var servicio = new Servicio
            {
                NombreServicio = dto.NombreServicio,
                Precio = dto.Precio,
                DuracionMinutos = dto.DuracionMinutos
            };

            _context.Servicios.Add(servicio);
            _context.SaveChanges();

            return Ok(servicio);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] CrearServicioDTO dto)
        {
            var servicio = _context.Servicios.Find(id);

            if (servicio == null)
                return NotFound("Servicio no encontrado");

            servicio.NombreServicio = dto.NombreServicio;
            servicio.Precio = dto.Precio;
            servicio.DuracionMinutos = dto.DuracionMinutos;

            _context.SaveChanges();

            return Ok(servicio);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var servicio = _context.Servicios.Find(id);

            if (servicio == null)
                return NotFound("Servicio no encontrado");

            // validación importante
            if (_context.Cita.Any(c => c.Servicio == id))
                return BadRequest("No se puede eliminar porque tiene citas asociadas");

            _context.Servicios.Remove(servicio);
            _context.SaveChanges();

            return Ok("Servicio eliminado");
        }
    }
}