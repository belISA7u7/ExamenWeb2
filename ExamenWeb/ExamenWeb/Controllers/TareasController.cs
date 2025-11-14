using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenWeb.Data;
using ExamenWeb.Models;

namespace ExamenWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly ProyectoContext _context;

        public TareasController(ProyectoContext context)
        {
            _context = context;
        }

        // 1. Listar tareas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarea>>> GetTareas()
        {
            var tareas = await _context.Tareas
                .Include(t => t.Responsable)
                .Include(t => t.Prioridad)
                .ToListAsync();

            return Ok(tareas);
        }

        // 2. Crear tareas
        [HttpPost]
        public async Task<ActionResult<Tarea>> CrearTarea(Tarea tarea)
        {
            tarea.FechaCreacion = System.DateTime.UtcNow;

            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTareaPorId), new { id = tarea.Id }, tarea);
        }

        // 3. Editar tareas
        [HttpPut("{id}")]
        public async Task<IActionResult> EditarTarea(int id, Tarea tarea)
        {
            if (id != tarea.Id)
            {
                return BadRequest("El id de la URL no coincide con el de la tarea.");
            }

            var existe = await _context.Tareas.AnyAsync(t => t.Id == id);
            if (!existe)
            {
                return NotFound();
            }

            _context.Entry(tarea).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 4. Eliminar tareas
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarTarea(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound();
            }

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Obtener tarea por id (uso interno para CreatedAtAction)
        [HttpGet("{id}")]
        public async Task<ActionResult<Tarea>> GetTareaPorId(int id)
        {
            var tarea = await _context.Tareas
                .Include(t => t.Responsable)
                .Include(t => t.Prioridad)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarea == null)
            {
                return NotFound();
            }

            return Ok(tarea);
        }

        // 5. Ordenar las tareas por prioridad (de Alta a Baja)
        [HttpGet("ordenadas-por-prioridad")]
        public async Task<ActionResult<IEnumerable<Tarea>>> GetTareasOrdenadasPorPrioridad()
        {
            var tareas = await _context.Tareas
                .Include(t => t.Responsable)
                .Include(t => t.Prioridad)
                .OrderByDescending(t => t.Prioridad!.Nombre)
                .ToListAsync();

            return Ok(tareas);
        }

        // 6. Buscar tareas por título
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Tarea>>> BuscarPorTitulo([FromQuery] string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                return BadRequest("Debe enviar un título para buscar.");
            }

            var tareas = await _context.Tareas
                .Include(t => t.Responsable)
                .Include(t => t.Prioridad)
                .Where(t => t.Titulo.Contains(titulo))
                .ToListAsync();

            return Ok(tareas);
        }

        // 7. Listar tareas asignadas por miembro
        [HttpGet("miembro/{idMiembro}")]
        public async Task<ActionResult<IEnumerable<Tarea>>> GetTareasPorMiembro(int idMiembro)
        {
            var tareas = await _context.Tareas
                .Include(t => t.Responsable)
                .Include(t => t.Prioridad)
                .Where(t => t.IdResponsable == idMiembro)
                .ToListAsync();

            return Ok(tareas);
        }
    }
}
