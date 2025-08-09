using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrivateTodoList.Data;
using PrivateTodoList.DTOs;
using PrivateTodoList.Models;


namespace PrivateTodoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly TareasDb _db;
        
        public TareasController(TareasDb db)
        {
            _db = db;
        }


        [HttpGet("list")]
        [Authorize]
        public async Task<IActionResult> Get()
        {
            var tareas = await _db.Tareas.ToListAsync();
            return Ok(tareas);
        }


        [HttpGet("get/{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var tarea = await _db.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound();
            }
            return Ok(tarea);
        }

        
        [HttpPost("add")]
        [Authorize]
        public async Task<ActionResult<Tarea>> Post (CrearTareaDTO dto)
        {
            var nuevaTarea = new Tarea
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Completada = false // Por defecto, una tarea nueva no está completada
            };

            _db.Tareas.Add(nuevaTarea);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = nuevaTarea.Id }, nuevaTarea);
        }


        [HttpPut("update/{id}")]
        [Authorize]
        public async Task<ActionResult<Tarea>> Post(int id, ActualizarTareaDTO dto)
        {
            var existingTarea = await _db.Tareas.FindAsync(id);
            if (existingTarea == null)
            {
                return NotFound();
            }
            existingTarea.Titulo = dto.Titulo;
            existingTarea.Descripcion = dto.Descripcion;
            existingTarea.Completada = dto.Completada;
            _db.Tareas.Update(existingTarea);

            await _db.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("delete/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteTarea(int id)
        {
            var tarea = await _db.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound();
            }
            _db.Tareas.Remove(tarea);
            await _db.SaveChangesAsync();
            return NoContent();
        }


    }
}
