//using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoApi.Data;
using ToDoApi.Core.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace ToDoApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ToDoController(AppDbContext context) 
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetToDos()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var todos = await _context.ToDoItems
                .Where(t => t.UserId == userId)
                .ToListAsync();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetToDo(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var todo = await _context.ToDoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }

        [HttpPost]
        public async Task<ActionResult<ToDoItem>> CreateTodo(ToDoItem todo)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            todo.UserId = userId;

            _context.ToDoItems.Add(todo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetToDo), new { id = todo.Id }, todo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateToDo(int id, ToDoItem todo)
        {
            if (id != todo.Id)
            {
                return BadRequest("Id mismatch");
            }
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var existing = await _context.ToDoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId ==userId);

            if (existing == null)
            {
                return NotFound();
            }
            existing.Title = todo.Title;
            existing.IsCompleted = todo.IsCompleted;
            existing.Tags = todo.Tags;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var todo = await _context.ToDoItems
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            
            if (todo == null)
            {
                return NotFound();
            }
            _context.ToDoItems.Remove(todo);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
