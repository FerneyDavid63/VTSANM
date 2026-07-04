public class MascotaDTO
{
    public string NombreMascota { get; set; }

    public string Especie { get; set; }

    public string Raza { get; set; }

    public string Sexo { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public int DocPersona { get; set; }   // Dueño de la mascota
}