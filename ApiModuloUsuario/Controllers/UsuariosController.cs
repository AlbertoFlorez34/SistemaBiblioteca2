using ApiModuloUsuario.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiModuloUsuario.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        // Simulación de una base de datos en memoria
        private static List<Usuario> usuarios = new List<Usuario>();

        // GET: api/usuarios
        [HttpGet]
        public IActionResult GetAll()
        {
            var activos = usuarios.Where(u => u.Activo).ToList();
            return Ok(activos);
        }

        // GET: api/usuarios/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id && u.Activo);
            if (usuario == null)
                return NotFound("Usuario no encontrado");
            return Ok(usuario);
        }

        // POST: api/usuarios
        [HttpPost]
        public IActionResult Create([FromBody] Usuario nuevoUsuario)
        {
            nuevoUsuario.Id = usuarios.Count + 1;
            usuarios.Add(nuevoUsuario);
            return CreatedAtAction(nameof(GetById), new { id = nuevoUsuario.Id }, nuevoUsuario);
        }

        // PUT: api/usuarios/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Usuario usuarioActualizado)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id && u.Activo);
            if (usuario == null)
                return NotFound("Usuario no encontrado");

            usuario.NombreCompleto = usuarioActualizado.NombreCompleto;
            usuario.Email = usuarioActualizado.Email;
            usuario.Telefono = usuarioActualizado.Telefono;
            usuario.TipoUsuario = usuarioActualizado.TipoUsuario;

            return NoContent();
        }

        // DELETE: api/usuarios/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id && u.Activo);
            if (usuario == null)
                return NotFound("Usuario no encontrado");

            usuario.Activo = false; // lo marcamos como inactivo
            return NoContent();
        }
    }
}
