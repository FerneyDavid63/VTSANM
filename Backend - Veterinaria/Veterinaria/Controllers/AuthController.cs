using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veterinaria.DTOs;
using Veterinaria.Models;

namespace Veterinaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly VeterinariaContext _context;

        public AuthController(VeterinariaContext context)
        {
            _context = context;
        }


        // REGISTRO
        [HttpPost("registro")]
        public async Task<IActionResult> Registro(RegistroUsuarioDTO dto)
        {
            var existe = await _context.Usuarios
                .AnyAsync(x => x.UserName == dto.UserName);


            if (existe)
                return BadRequest("El usuario ya existe");


            Persona persona = new Persona
            {
                DocPersona = dto.DocPersona,
                TipoDoc = dto.TipoDoc,
                PrimerNombre = dto.PrimerNombre,
                PrimerApellido = dto.PrimerApellido,
                Email = dto.Email,
                Telefono = dto.Telefono
            };


            _context.Personas.Add(persona);

            await _context.SaveChangesAsync();


            Usuario usuario = new Usuario
            {
                UserName = dto.UserName,
                PasswordHash = dto.Password,
                PersonaDocPersona = dto.DocPersona,
                Rol = "Usuario"
            };


            _context.Usuarios.Add(usuario);


            await _context.SaveChangesAsync();


            return Ok("Usuario registrado correctamente");
        }



        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                x.UserName == dto.UserName &&
                x.PasswordHash == dto.Password);


            if (usuario == null)
                return Unauthorized("Datos incorrectos");


            return Ok(new
            {
                mensaje = "Login correcto",
                usuario = usuario.UserName,
                rol = usuario.Rol
            });

        }

    }
}