namespace ApiModuloUsuario.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string TipoUsuario { get; set; } // Ejemplo: "INVITADO", "AFILIADO", "EMPLEADO"
        public bool Activo { get; set; } = true;
    }
}
