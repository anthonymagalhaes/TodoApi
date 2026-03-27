using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using MeuTodo.Data;
using MeuTodo.Models;
using MeuTodo.ViewsModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MeuTodo.Controller
{
    [ApiController]
    [Route("v1")]
    public class TodoController : ControllerBase
    {
        [HttpGet]
        [Route("todos")]
        public async Task<IActionResult> GetAsync(
            [FromServices] AppDbContext context
        )
        {
            var todos = await context.Todos.AsNoTracking().ToListAsync();
            return Ok(todos);
        }

        [HttpGet]
        [Route("todos/{id}")]
        public async Task<IActionResult> GetById(
            [FromServices] AppDbContext context,[FromRoute]int id
        )
        {
            var todos = await context.Todos.AsNoTracking().FirstOrDefaultAsync(x => x.Id ==id);
            return todos == null ? NotFound() : Ok(todos);
        }

        [HttpPost]
        [Route("todos")]
        public async Task<IActionResult> PostAsync([FromServices] AppDbContext context,[FromBody] CreateTodoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var todo = new Todo
            {
                Date = DateTime.Now,
                Done = false,
                Title = model.Title
            };

            await context.Todos.AddAsync(todo);
            await context.SaveChangesAsync();
            return Created($"v1/todos/{todo.Id}",todo);
        }

        [HttpPut("todos/{id}")]
         public async Task<IActionResult> PutAsync([FromServices] AppDbContext context,[FromBody] CreateTodoViewModel model,[FromRoute] int id)
        {
            if(!ModelState.IsValid){
                return BadRequest();
            }

            var todo = await context.Todos.FirstOrDefaultAsync(x => x.Id == id);
            if(todo == null)
            {
                return NotFound();
            }

            todo.Title = model.Title;
            
            context.Todos.Update(todo);
            await context.SaveChangesAsync();
            return Ok(todo);
        }

        [HttpDelete("todos/{id}")]
        public async Task<IActionResult> DeleteAsync([FromServices] AppDbContext context,[FromRoute] int id)
        {
            var todo = await context.Todos.FirstOrDefaultAsync(x => x.Id == id);
            context.Todos.Remove(todo);
            await context.SaveChangesAsync();
            return Ok(todo);
            }
}
}