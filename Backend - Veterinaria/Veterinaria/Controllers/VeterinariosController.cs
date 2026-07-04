using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veterinaria.DTOs;
using Veterinaria.Models;


namespace Veterinaria.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class VeterinariosController : ControllerBase
    {

        private readonly VeterinariaContext _context;


        public VeterinariosController(VeterinariaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var veterinarios = _context.Veterinarios
                .Select(v => new
                {
                    v.IdVeterinario,
                    v.PersonaDocPersona,

                    Nombre = v.PersonaDocPersonaNavigation.PrimerNombre + " " +
                             v.PersonaDocPersonaNavigation.PrimerApellido,

                    v.Especialidad
                })
                .ToList();

            return Ok(veterinarios);
        }

        [HttpPost]
        public IActionResult Post([FromBody] VeterinarioDTO dto)
        {
            var persona = _context.Personas.Find(dto.PersonaDocPersona);

            if (persona == null)
            {
                return BadRequest("La persona no existe.");
            }

            if (_context.Veterinarios.Any(v => v.PersonaDocPersona == dto.PersonaDocPersona))
            {
                return BadRequest("La persona ya está registrada como veterinario.");
            }

            var veterinario = new Veterinario
            {
                PersonaDocPersona = dto.PersonaDocPersona,
                Especialidad = dto.Especialidad
            };

            _context.Veterinarios.Add(veterinario);
            _context.SaveChanges();

            return Ok(veterinario);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] VeterinarioDTO dto)
        {
            var veterinario = _context.Veterinarios.Find(id);

            if (veterinario == null)
            {
                return NotFound("El veterinario no existe.");
            }

            var persona = _context.Personas.Find(dto.PersonaDocPersona);

            if (persona == null)
            {
                return BadRequest("La persona no existe.");
            }

            veterinario.PersonaDocPersona = dto.PersonaDocPersona;
            veterinario.Especialidad = dto.Especialidad;

            _context.SaveChanges();

            return Ok(veterinario);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var veterinario = _context.Veterinarios.Find(id);

            if (veterinario == null)
            {
                return NotFound("El veterinario no existe.");
            }

            if (_context.Cita.Any(c => c.Veterinario == id))
            {
                return BadRequest("No se puede eliminar el veterinario porque tiene citas registradas.");
            }

            if (_context.DetalleHistoriaClinicas.Any(d => d.Veterinario == id))
            {
                return BadRequest("No se puede eliminar el veterinario porque tiene historias clínicas registradas.");
            }

            _context.Veterinarios.Remove(veterinario);
            _context.SaveChanges();

            return Ok("Veterinario eliminado correctamente.");
        }
    }
}