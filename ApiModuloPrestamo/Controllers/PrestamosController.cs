using ApiModuloPrestamo.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiModuloPrestamo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamosController : ControllerBase
    {
        // Simulación de base de datos en memoria
        private static List<Prestamo> prestamos = new List<Prestamo>
        {
            new Prestamo { Id = 1, LibroId = 1, UsuarioId = 2, FechaPrestamo = DateTime.Now.AddDays(-3), FechaDevolucion = DateTime.Now.AddDays(7), Devuelto = false },
            new Prestamo { Id = 2, LibroId = 2, UsuarioId = 1, FechaPrestamo = DateTime.Now.AddDays(-10), FechaDevolucion = DateTime.Now.AddDays(-2), Devuelto = true }
        };

        // 1. GET /api/prestamos → Listar todos los préstamos
        [HttpGet]
        public ActionResult<IEnumerable<Prestamo>> GetPrestamos()
        {
            return Ok(prestamos);
        }

        // 2. GET /api/prestamos/{id} → Obtener préstamo por ID
        [HttpGet("{id}")]
        public ActionResult<Prestamo> GetPrestamo(int id)
        {
            var prestamo = prestamos.FirstOrDefault(p => p.Id == id);
            if (prestamo == null)
                return NotFound($"No se encontró el préstamo con ID {id}");

            return Ok(prestamo);
        }

        //  3. POST /api/prestamos → Crear nuevo préstamo
        [HttpPost]
        public ActionResult<Prestamo> CrearPrestamo([FromBody] Prestamo nuevoPrestamo)
        {
            nuevoPrestamo.Id = prestamos.Count > 0 ? prestamos.Max(p => p.Id) + 1 : 1;
            nuevoPrestamo.FechaPrestamo = DateTime.Now;
            prestamos.Add(nuevoPrestamo);
            return CreatedAtAction(nameof(GetPrestamo), new { id = nuevoPrestamo.Id }, nuevoPrestamo);
        }

        //  4. PUT /api/prestamos/{id} → Actualizar préstamo
        [HttpPut("{id}")]
        public IActionResult ActualizarPrestamo(int id, [FromBody] Prestamo prestamoActualizado)
        {
            var prestamo = prestamos.FirstOrDefault(p => p.Id == id);
            if (prestamo == null)
                return NotFound($"No se encontró el préstamo con ID {id}");

            prestamo.LibroId = prestamoActualizado.LibroId;
            prestamo.UsuarioId = prestamoActualizado.UsuarioId;
            prestamo.FechaPrestamo = prestamoActualizado.FechaPrestamo;
            prestamo.FechaDevolucion = prestamoActualizado.FechaDevolucion;
            prestamo.Devuelto = prestamoActualizado.Devuelto;

            return NoContent();
        }

        //  5. DELETE /api/prestamos/{id} → Eliminar préstamo
        [HttpDelete("{id}")]
        public IActionResult EliminarPrestamo(int id)
        {
            var prestamo = prestamos.FirstOrDefault(p => p.Id == id);
            if (prestamo == null)
                return NotFound($"No se encontró el préstamo con ID {id}");

            prestamos.Remove(prestamo);
            return NoContent();
        }
    }
}
