namespace Veterinaria.DTOs
{
    public class CrearServicioDTO
    {
        public string NombreServicio { get; set; } = null!;
        public decimal? Precio { get; set; }
        public int? DuracionMinutos { get; set; }
    }
}