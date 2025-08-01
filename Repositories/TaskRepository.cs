using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskHub.Data;
using TaskHub.Models.Entities;
using TaskHub.Interfaces;

namespace TaskHub.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync() =>
            await _context.Tasks
                          .Include(t => t.User)
                          .ToListAsync();

        // Changed return type to TaskItem? to reflect nullable result
        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                          .Include(t => t.User)
                          .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId) =>
            await _context.Tasks
                          .Where(t => t.UserId == userId)
                          .Include(t => t.User)
                          .ToListAsync();

        public async Task AddAsync(TaskItem task) =>
            await _context.Tasks.AddAsync(task);

        public void Update(TaskItem task) =>
            _context.Tasks.Update(task);

        public void Delete(TaskItem task) =>
            _context.Tasks.Remove(task);

        public async Task SaveAsync() =>
            await _context.SaveChangesAsync();
    }
}
