using TaskManagerAPI.Dtos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services;

public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<TaskItem>>(_tasks.ToList());
        }
    }

    public Task<TaskItem?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));
        }
    }

    public Task<TaskItem> CreateAsync(CreateTaskDto dto)
    {
        lock (_lock)
        {
            var task = new TaskItem
            {
                Id = _nextId++,
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = false,
                CreatedDate = DateTime.UtcNow
            };
            _tasks.Add(task);
            return Task.FromResult(task);
        }
    }

    public Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return Task.FromResult(false);

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.IsCompleted = dto.IsCompleted;
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return Task.FromResult(false);

            _tasks.Remove(task);
            return Task.FromResult(true);
        }
    }
}