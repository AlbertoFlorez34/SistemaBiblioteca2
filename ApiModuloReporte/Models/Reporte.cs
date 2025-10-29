namespace ApiModuloReporte.Models
{
    public class Reporte
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Autor { get; set; } = string.Empty;
    }
}
