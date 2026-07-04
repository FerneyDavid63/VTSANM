using Microsoft.AspNetCore.Mvc;
using Veterinaria.DTOs;
using Veterinaria.Models;
using Microsoft.EntityFrameworkCore;


namespace Veterinaria.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class MascotasController : ControllerBase
    {

        private readonly VeterinariaContext _context;


        public MascotasController(VeterinariaContext context)
        {
            _context = context;
        }



        // LISTAR MASCOTAS

        [HttpGet]
        public IActionResult Get()
        {
            var mascotas = _context.Mascota
                .Select(m => new MascotaListDTO
                {
                    IdMascota = m.IdMascota,
                    NombreMascota = m.NombreMascota,
                    Especie = m.Especie,
                    Raza = m.Raza,
                    Sexo = m.Sexo,
                    FechaNacimiento = m.FechaNacimiento,

                    Dueno = _context.Personas
                        .Where(p => p.DocPersona == m.Dueno)
                        .Select(p => p.PrimerNombre + " " + p.PrimerApellido)
                        .FirstOrDefault()
                })
                .ToList();

            return Ok(mascotas);
        }



        // CREAR MASCOTA

        [HttpPost]
        public IActionResult Post(MascotaDTO dto)
        {
            // Verificar que el dueño exista
            var persona = _context.Personas.FirstOrDefault(p => p.DocPersona == dto.DocPersona);

            if (persona == null)
            {
                return BadRequest("La persona (dueño) no existe.");
            }

            var mascota = new Mascotum
            {
                NombreMascota = dto.NombreMascota,
                Especie = dto.Especie,
                Raza = dto.Raza,
                Sexo = dto.Sexo,
                FechaNacimiento = dto.FechaNacimiento.HasValue
                    ? DateOnly.FromDateTime(dto.FechaNacimiento.Value)
                    : null,

                Dueno = dto.DocPersona
            };

            _context.Mascota.Add(mascota);
            _context.SaveChanges();

            return Ok("Mascota registrada correctamente.");
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, MascotaDTO dto)
        {
            var mascota = _context.Mascota.Find(id);

            if (mascota == null)
            {
                return NotFound("La mascota no existe.");
            }

            mascota.NombreMascota = dto.NombreMascota;
            mascota.Especie = dto.Especie;
            mascota.Raza = dto.Raza;
            mascota.Sexo = dto.Sexo;

            mascota.FechaNacimiento = dto.FechaNacimiento.HasValue
                ? DateOnly.FromDateTime(dto.FechaNacimiento.Value)
                : null;

            mascota.Dueno = dto.DocPersona;

            _context.SaveChanges();

            return Ok(mascota);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var mascota = _context.Mascota.Find(id);

            if (mascota == null)
            {
                return NotFound("La mascota no existe.");
            }

            _context.Mascota.Remove(mascota);

            _context.SaveChanges();

            return Ok("Mascota eliminada correctamente.");
        }

    }
}