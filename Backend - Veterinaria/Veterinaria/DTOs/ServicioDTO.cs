namespace Veterinaria.DTOs
{
    public class ServicioDTO
    {
        public int IdServicio { get; set; }
        public string NombreServicio { get; set; } = null!;
        public decimal? Precio { get; set; }
        public int? DuracionMinutos { get; set; }
    }
}