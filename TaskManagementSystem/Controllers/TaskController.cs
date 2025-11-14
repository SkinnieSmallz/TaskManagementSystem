using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Controllers
{
    public class TaskController : Controller
    {
        private readonly DatabaseHelper _dbHelper;

        public TaskController(IConfiguration configuration)
        {
            _dbHelper = new DatabaseHelper(configuration);
        }

        public IActionResult Index()
        {
            var tasks = _dbHelper.GetAllTasks();
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            if (ModelState.IsValid)
            {
                task.CreatedDate = DateTime.Now;
                bool success = _dbHelper.CreateTask(task);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Task created successfully!";
                    return RedirectToAction("Index");
                }
                
                ModelState.AddModelError("", "Failed to create task");
            }
            
            return View(task);
        }

        public IActionResult Edit(int id)
        {
            var task = _dbHelper.GetTaskById(id);
            
            if (task == null)
            {
                return NotFound();
            }
            
            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem task)
        {
            if (ModelState.IsValid)
            {
                bool success = _dbHelper.UpdateTask(task);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Task updated successfully!";
                    return RedirectToAction("Index");
                }
                
                ModelState.AddModelError("", "Failed to update task");
            }
            
            return View(task);
        }

        public IActionResult Delete(int id)
        {
            var task = _dbHelper.GetTaskById(id);
            
            if (task == null)
            {
                return NotFound();
            }
            
            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            bool success = _dbHelper.DeleteTask(id);
            
            if (success)
            {
                TempData["SuccessMessage"] = "Task deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete task";
            }
            
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var task = _dbHelper.GetTaskById(id);
            
            if (task == null)
            {
                return NotFound();
            }
            
            return View(task);
        }
    }
}
