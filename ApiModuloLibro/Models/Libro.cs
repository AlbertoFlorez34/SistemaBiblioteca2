namespace ApiModuloLibro.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int CantidadDisponible { get; set; }
        public bool Activo { get; set; } = true;
    }
}
