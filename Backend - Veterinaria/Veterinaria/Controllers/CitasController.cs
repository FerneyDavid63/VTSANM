using Microsoft.AspNetCore.Mvc;
using Veterinaria.DTOs;
using Veterinaria.Models;


namespace Veterinaria.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CitasController : ControllerBase
    {

        private readonly VeterinariaContext _context;


        public CitasController(VeterinariaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var citas = _context.Cita
                .Select(c => new
                {
                    c.IdCita,
                    c.FechaHora,

                    Mascota = _context.Mascota
                        .Where(m => m.IdMascota == c.Mascota)
                        .Select(m => m.NombreMascota)
                        .FirstOrDefault(),

                    Veterinario = _context.Veterinarios
                        .Where(v => v.IdVeterinario == c.Veterinario)
                        .Select(v =>
                            v.PersonaDocPersonaNavigation.PrimerNombre + " " +
                            v.PersonaDocPersonaNavigation.PrimerApellido)
                        .FirstOrDefault(),

                    Servicio = _context.Servicios
                        .Where(s => s.IdServicio == c.Servicio)
                        .Select(s => s.NombreServicio)
                        .FirstOrDefault(),

                    EstadoId = c.Estado, // 👈 IMPORTANTE PARA EL SELECT

                    Estado = _context.EstadoCita
                        .Where(e => e.IdEstado == c.Estado)
                        .Select(e => e.NombreEstado)
                        .FirstOrDefault(),

                    c.Observaciones
                })
                .ToList();

            return Ok(citas);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var cita = _context.Cita
                .Where(c => c.IdCita == id)
                .Select(c => new
                {
                    c.IdCita,
                    c.FechaHora,

                    Mascota = c.Mascota,
                    Veterinario = c.Veterinario,
                    Servicio = c.Servicio,

                    Observaciones = c.Observaciones
                })
                .FirstOrDefault();

            if (cita == null)
                return NotFound();

            return Ok(cita);
        }

        [HttpPost]
        public IActionResult Post([FromBody] CrearCitaDTO dto)
        {
            if (!_context.Mascota.Any(m => m.IdMascota == dto.Mascota))
                return BadRequest("Mascota no existe");

            if (!_context.Veterinarios.Any(v => v.IdVeterinario == dto.Veterinario))
                return BadRequest("Veterinario no existe");

            if (!_context.Servicios.Any(s => s.IdServicio == dto.Servicio))
                return BadRequest("Servicio no existe");

            // Estado inicial: Pendiente = 1
            var cita = new Citum
            {
                FechaHora = dto.FechaHora,
                Mascota = dto.Mascota,
                Veterinario = dto.Veterinario,
                Servicio = dto.Servicio,
                Estado = 1, // 👈 IMPORTANTE
                Observaciones = dto.Observaciones,
                FechaCreacion = DateTime.Now
            };

            _context.Cita.Add(cita);
            _context.SaveChanges();

            return Ok(new
            {
                mensaje = "Cita creada correctamente",
                id = cita.IdCita
            });
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] EditarCitaDTO dto)
        {
            var cita = _context.Cita.Find(id);

            if (cita == null)
                return NotFound("Cita no existe");

            // no permitir editar si está cancelada o resuelta
            if (cita.Estado == 3 || cita.Estado == 4)
                return BadRequest("No se puede editar esta cita");

            if (!_context.Veterinarios.Any(v => v.IdVeterinario == dto.Veterinario))
                return BadRequest("Veterinario no existe");

            if (!_context.Servicios.Any(s => s.IdServicio == dto.Servicio))
                return BadRequest("Servicio no existe");

            cita.FechaHora = dto.FechaHora;
            cita.Veterinario = dto.Veterinario;
            cita.Servicio = dto.Servicio;
            cita.Observaciones = dto.Observaciones;

            _context.SaveChanges();

            return Ok(cita);
        }
        [HttpPut("{id}/cancelar")]
        public IActionResult Cancelar(int id)
        {
            var cita = _context.Cita.Find(id);

            if (cita == null)
                return NotFound("Cita no existe");

            cita.Estado = 4; // Cancelada

            _context.SaveChanges();

            return Ok("Cita cancelada");
        }
        [HttpPut("{id}/estado")]
        public IActionResult CambiarEstado(int id, [FromBody] CambiarEstadoDTO dto)
        {
            var cita = _context.Cita.Find(id);

            if (cita == null)
                return NotFound("Cita no existe");

            if (!_context.EstadoCita.Any(e => e.IdEstado == dto.Estado))
                return BadRequest("Estado no existe");

            cita.Estado = dto.Estado;

            _context.SaveChanges();

            return Ok(cita);
        }


    }
}