using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiDemo.Model;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemController : ControllerBase
    {
        private static readonly List<TodoItem> _TodoItem = new()
        {
            new TodoItem
            {
                Id = 1,
                Name = "Learn .NET Core",
                IsComplete = true,
                Secret = "Shh"
            },
            new TodoItem
            {
                Id = 2,
                Name = "Build Web API",
                IsComplete = false,
                Secret = "Secret-2"
            }
        };

        private static long nextId = 3;

        [HttpGet]
        public ActionResult<List<TodoItem>> GetTodoItem()
        {
            return _TodoItem;
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetTodoItem(long id)
        {
            var todoItem = _TodoItem.FirstOrDefault(t => t.Id == id);
            if (todoItem == null) { return NotFound(); }
            return todoItem;
        }
        [HttpPost]
        public void PostTodoItem(TodoItem todoItem)
        {
            todoItem.Id = nextId++;
            _TodoItem.Add(todoItem);
        }

        [HttpDelete("{id}")]
        public void DeleteTodoItem(long id)
        {
            var todoItem = _TodoItem.FirstOrDefault(t => t.Id == id);
            _TodoItem.Remove(todoItem);
        }

        [HttpPut("{id}")]
        public ActionResult PutTodoItem(long id, TodoItem todoItem)
        {
            if (id != todoItem.Id)
            {
                return BadRequest();
            }
            var existingItem = _TodoItem.FirstOrDefault(t => t.Id == id);
            if (existingItem == null)
            {
                return NotFound();
            }

            existingItem.Name = todoItem.Name;
            existingItem.IsComplete = todoItem.IsComplete; ;
            return NoContent();
        }
    }
}
