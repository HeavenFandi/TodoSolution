using Microsoft.AspNetCore.Mvc;
using TodoSolution.Business;

namespace TodoSolution.Web.Controllers
{
    public class TaskController : Controller
    {
        private readonly TaskService _taskService;

        public TaskController(TaskService taskService)
        {
            _taskService = taskService;
        }

        public IActionResult Index()
        {
            var tasks = _taskService.GetTasks();
            return View(tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string title)
        {
            _taskService.AddTask(title);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            _taskService.CompleteTask(id);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult DeleteTask(int id)
        {
            _taskService.DeleteTask(id);
            return RedirectToAction("Index");
        }

      
        [HttpPost]
        public IActionResult EditTask(int id, string newTitle)
        {
            _taskService.EditTask(id, newTitle);
            return RedirectToAction("Index");
        }
    }
}