using System.Collections.Generic;
using System.Threading.Tasks;
using TaskHub.Models.Entities;

namespace TaskHub.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync();
Task<TaskItem?> GetByIdAsync(int id);

        Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId);
        Task AddAsync(TaskItem task);
        void Update(TaskItem task);
        void Delete(TaskItem task);
        Task SaveAsync();
    }
}
