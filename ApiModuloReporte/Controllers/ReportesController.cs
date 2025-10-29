using ApiModuloReporte.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiModuloReporte.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private static List<Reporte> reportes = new List<Reporte>();

        // GET /api/reportes
        [HttpGet]
        public IActionResult GetReportes()
        {
            return Ok(reportes);
        }

        // GET /api/reportes/{id}
        [HttpGet("{id}")]
        public IActionResult GetReporte(int id)
        {
            var reporte = reportes.FirstOrDefault(r => r.Id == id);
            if (reporte == null)
                return NotFound("Reporte no encontrado.");

            return Ok(reporte);
        }

        // POST /api/reportes
        [HttpPost]
        public IActionResult CrearReporte([FromBody] Reporte nuevoReporte)
        {
            nuevoReporte.Id = reportes.Count + 1;
            nuevoReporte.Fecha = DateTime.Now;
            reportes.Add(nuevoReporte);
            return CreatedAtAction(nameof(GetReporte), new { id = nuevoReporte.Id }, nuevoReporte);
        }

        // PUT /api/reportes/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarReporte(int id, [FromBody] Reporte reporteActualizado)
        {
            var reporte = reportes.FirstOrDefault(r => r.Id == id);
            if (reporte == null)
                return NotFound("Reporte no encontrado.");

            reporte.Titulo = reporteActualizado.Titulo;
            reporte.Autor = reporteActualizado.Autor;
            return Ok(reporte);
        }

        // DELETE /api/reportes/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarReporte(int id)
        {
            var reporte = reportes.FirstOrDefault(r => r.Id == id);
            if (reporte == null)
                return NotFound("Reporte no encontrado.");

            reportes.Remove(reporte);
            return NoContent();
        }
    }
}
