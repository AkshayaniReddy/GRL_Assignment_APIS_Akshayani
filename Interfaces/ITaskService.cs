using System.Collections.Generic;
using System.Threading.Tasks;
using TaskHub.Models.Entities;
using TaskHub.Models.DTOs;

namespace TaskHub.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();
        Task<TaskItem?> GetTaskByIdAsync(int id); // correct (nullable)

        Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId);
        Task<TaskItem> CreateTaskAsync(TaskItemDTO dto);
        Task<bool> UpdateTaskAsync(int id, UpdateTaskDTO dto);
        Task<bool> UpdateTaskStatusAsync(int id, TaskStatus status);
        Task<bool> DeleteTaskAsync(int id);
    }
}
