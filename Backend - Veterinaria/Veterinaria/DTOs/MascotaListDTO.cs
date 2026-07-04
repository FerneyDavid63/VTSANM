namespace Veterinaria.DTOs
{
    public class MascotaListDTO
    {
        public int IdMascota { get; set; }

        public string NombreMascota { get; set; }

        public string Especie { get; set; }

        public string Raza { get; set; }

        public string Sexo { get; set; }

        public DateOnly? FechaNacimiento { get; set; }

        public string Dueno { get; set; }
    }
}