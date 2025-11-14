using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksApiController : ControllerBase
    {
        private readonly DatabaseHelper _dbHelper;

        public TasksApiController(IConfiguration configuration)
        {
            _dbHelper = new DatabaseHelper(configuration);
        }

        // GET: api/TasksApi
        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetTasks()
        {
            var tasks = _dbHelper.GetAllTasks();
            return Ok(tasks);
        }

        // GET: api/TasksApi/5
        [HttpGet("{id}")]
        public ActionResult<TaskItem> GetTask(int id)
        {
            var task = _dbHelper.GetTaskById(id);

            if (task == null)
            {
                return NotFound(new { message = "Task not found" });
            }

            return Ok(task);
        }

        // POST: api/TasksApi
        [HttpPost]
        public ActionResult<TaskItem> CreateTask(TaskItem task)
        {
            task.CreatedDate = DateTime.Now;
            bool success = _dbHelper.CreateTask(task);

            if (success)
            {
                return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
            }

            return BadRequest(new { message = "Failed to create task" });
        }

        // PUT: api/TasksApi/5
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            bool success = _dbHelper.UpdateTask(task);

            if (success)
            {
                return NoContent();
            }

            return NotFound(new { message = "Task not found" });
        }

        // DELETE: api/TasksApi/5
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            bool success = _dbHelper.DeleteTask(id);

            if (success)
            {
                return NoContent();
            }

            return NotFound(new { message = "Task not found" });
        }

        // POST: api/TasksApi/5/toggle
        [HttpPost("{id}/toggle")]
        public IActionResult ToggleCompletion(int id)
        {
            bool success = _dbHelper.ToggleTaskCompletion(id);

            if (success)
            {
                return Ok(new { message = "Task completion toggled" });
            }

            return NotFound(new { message = "Task not found" });
        }
    }
}
