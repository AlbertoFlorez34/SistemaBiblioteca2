using ApiModuloLibro.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiModuloLibro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private static List<Libro> libros = new List<Libro>();

        // GET: api/libros
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(libros.Where(l => l.Activo));
        }

        // GET: api/libros/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var libro = libros.FirstOrDefault(l => l.Id == id && l.Activo);
            if (libro == null)
                return NotFound("Libro no encontrado");
            return Ok(libro);
        }

        // POST: api/libros
        [HttpPost]
        public IActionResult Create([FromBody] Libro nuevoLibro)
        {
            nuevoLibro.Id = libros.Count + 1;
            libros.Add(nuevoLibro);
            return CreatedAtAction(nameof(GetById), new { id = nuevoLibro.Id }, nuevoLibro);
        }

        // PUT: api/libros/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Libro libroActualizado)
        {
            var libro = libros.FirstOrDefault(l => l.Id == id && l.Activo);
            if (libro == null)
                return NotFound("Libro no encontrado");

            libro.Titulo = libroActualizado.Titulo;
            libro.Autor = libroActualizado.Autor;
            libro.CantidadDisponible = libroActualizado.CantidadDisponible;

            return NoContent();
        }

        // DELETE: api/libros/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var libro = libros.FirstOrDefault(l => l.Id == id && l.Activo);
            if (libro == null)
                return NotFound("Libro no encontrado");

            libro.Activo = false; // en lugar de eliminarlo, lo marcamos inactivo
            return NoContent();
        }
    }
}
