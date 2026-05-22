using System.Collections.Generic;
using TodoSolution.DataAccess;
using TodoSolution.DataAccess.Models;

namespace TodoSolution.Business
{
    public class TaskService
    {
        private readonly TaskRepository _repository;

        public TaskService(TaskRepository repository)
        {
            _repository = repository;
        }

        public List<TaskItem> GetTasks() => _repository.GetAll();

        public void AddTask(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                _repository.Add(new TaskItem { Title = title, IsComplete = false });
            }
        }

        public void CompleteTask(int id)

        {
            var task = _repository.GetById(id);
            if (task != null)
            {
                task.IsComplete = true;
            }
        }
        public void DeleteTask(int id)
        {
            _repository.Delete(id);
        }

      
        public void EditTask(int id, string newTitle)
        {
            var task = _repository.GetById(id);
            if (task != null && !string.IsNullOrWhiteSpace(newTitle))
            {
                task.Title = newTitle;
            }
        }
    }
}