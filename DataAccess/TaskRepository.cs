using System.Collections.Generic;
using System.Linq;
using TodoSolution.DataAccess.Models;

namespace TodoSolution.DataAccess
{
    public class TaskRepository
    {
      
        private static List<TaskItem> _tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "المهمة الأولى في مشروع الطبقات", IsComplete = false }
        };

        public List<TaskItem> GetAll() => _tasks;

        public void Add(TaskItem task)
        {
            task.Id = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
            _tasks.Add(task);
        }

        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

     
    public void Delete(int id)
{
    var task = GetById(id);
    if (task != null)
    {
        _tasks.Remove(task);
    }
}
    }
}