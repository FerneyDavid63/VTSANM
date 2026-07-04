using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veterinaria.DTOs;
using Veterinaria.Models;

namespace Veterinaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        private readonly VeterinariaContext _context;

        public PersonaController(VeterinariaContext context)
        {
            _context = context;
        }

        // GET: api/Persona
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Persona>>> GetPersonas()
        {
            return await _context.Personas.ToListAsync();
        }



        // POST: api/Persona
        [HttpPost]
        public async Task<ActionResult> CrearPersona(PersonaDTO dto)
        {
            if (await _context.Personas.AnyAsync(p => p.DocPersona == dto.DocPersona))
            {
                return BadRequest("Ya existe una persona con ese documento.");
            }

            var persona = new Persona
            {
                DocPersona = dto.DocPersona,
                TipoDoc = dto.TipoDoc,
                PrimerNombre = dto.PrimerNombre,
                SegundoNombre = dto.SegundoNombre,
                PrimerApellido = dto.PrimerApellido,
                SegundoApellido = dto.SegundoApellido,
                Email = dto.Email,
                Telefono = dto.Telefono
            };

            _context.Personas.Add(persona);
            await _context.SaveChangesAsync();

            return Ok("Persona registrada correctamente.");
        }

        [HttpPut("{docPersona}")]
        public IActionResult Put(int docPersona, PersonaDTO dto)
        {
            var persona = _context.Personas.Find(docPersona);

            if (persona == null)
            {
                return NotFound("La persona no existe.");
            }

            persona.TipoDoc = dto.TipoDoc;
            persona.PrimerNombre = dto.PrimerNombre;    
            persona.SegundoNombre = dto.SegundoNombre;
            persona.PrimerApellido= dto.PrimerApellido;
            persona.SegundoApellido= dto.SegundoApellido;
            persona.Email = dto.Email;
            persona.Telefono = dto.Telefono;

            _context.SaveChanges();

            return Ok(persona);
        }

        [HttpDelete("{docPersona}")]
        public IActionResult Delete(int docPersona)
        {
            var persona = _context.Personas.Find(docPersona);

            if (persona == null)
            {
                return NotFound("La persona no existe.");
            }

            _context.Personas.Remove(persona);
            _context.SaveChanges();

            return Ok("Persona eliminada correctamente.");
        }
    }
}