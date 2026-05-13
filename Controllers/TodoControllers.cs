using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeuTodo.Models;
using MeuTodo.ViewModels;
using MeuTodo.Data;

namespace MeuTodo.Controllers
{
    [ApiController]
    [Route("v1")]
    public class TodoControllers : ControllerBase
    {
       [HttpGet("todos")]
       public async Task<IActionResult> GetAsync([FromServices] AppDbContext context)
       {
            var todos = await context.Todos.AsNoTracking().ToListAsync();
            return Ok(todos);
       }

       [HttpGet("todos/{id}")]
       public async Task<IActionResult> GetByIdAsync([FromServices] AppDbContext context, [FromRoute] int id)
       {
            var todo = await context.Todos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return todo == null ? NotFound() : Ok(todo);
       }

       [HttpPost("todos")]
       public async Task<IActionResult> PostAsync([FromServices] AppDbContext context, [FromBody] CreateTodomodel model)
       {
            if (!ModelState.IsValid) return BadRequest();

            var todo = new Todo
            {
                Date = DateTime.Now,
                Done = false,
                Title = model.Title
            };

            try
            {
                await context.Todos.AddAsync(todo);
                await context.SaveChangesAsync();
                return Created($"v1/todos/{todo.Id}", todo);
            }
            catch
            {
                return StatusCode(500, "Falha interna ao criar tarefa.");
            }
       }
      
       [HttpPut("todos/{id}")]
       public async Task<IActionResult> PutAsync( 
           [FromServices] AppDbContext context,
           [FromBody] CreateTodomodel model, 
           [FromRoute] int id)
        {
            if (!ModelState.IsValid) return BadRequest();

            var todo = await context.Todos.FirstOrDefaultAsync(x => x.Id == id);
            if (todo == null) return NotFound();
            
            try
            {
               todo.Title = model.Title;
               context.Todos.Update(todo);
               await context.SaveChangesAsync();
               return Ok(todo);
            }
            catch
            {
                return StatusCode(500, "Falha ao atualizar tarefa.");
            }
        }

       [HttpDelete("todos/{id}")]
       public async Task<IActionResult> DeleteAsync( 
           [FromServices] AppDbContext context,
           [FromRoute] int id)
        {
            var todo = await context.Todos.FirstOrDefaultAsync(x => x.Id == id);
            
            if (todo == null) return NotFound();

            try
            {
                 context.Todos.Remove(todo);
                 await context.SaveChangesAsync();
                 return Ok();
            }
            catch
            {
                return StatusCode(500, "Falha ao excluir tarefa.");
            }
        }
    }
}