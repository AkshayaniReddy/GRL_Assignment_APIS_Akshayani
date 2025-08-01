using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using TaskHub.Models.DTOs;
using TaskHub.Models.Entities;
using TaskHub.Repositories;
using TaskHub.Interfaces;

namespace TaskHub.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync() =>
            await _repo.GetAllAsync();

public async Task<TaskItem> GetTaskByIdAsync(int id)
{
    var task = await _repo.GetByIdAsync(id);
    if (task == null)
        throw new KeyNotFoundException($"Task with ID {id} not found.");
    return task;
}



        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId) =>
            await _repo.GetByUserIdAsync(userId);

        public async Task<TaskItem> CreateTaskAsync(TaskItemDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.DueDate <= DateTime.UtcNow)
                throw new ArgumentException("Due date must be in the future.");

            var task = _mapper.Map<TaskItem>(dto);
            task.Status = (Models.Entities.TaskStatus)TaskStatus.Pending;

            await _repo.AddAsync(task);
            await _repo.SaveAsync();
            return task;
        }

        public async Task<bool> UpdateTaskAsync(int id, UpdateTaskDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.DueDate <= DateTime.UtcNow)
                throw new ArgumentException("Due date must be in the future.");

            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Priority = (Models.Entities.TaskPriority)dto.Priority;
            task.DueDate = dto.DueDate;

            _repo.Update(task);
            await _repo.SaveAsync();
            return true;
        }

        public async Task<bool> UpdateTaskStatusAsync(int id, TaskStatus status)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            if ((int)status < (int)task.Status)
                return false; // Status rollback not allowed

            task.Status = (Models.Entities.TaskStatus)status;
            _repo.Update(task);
            await _repo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _repo.GetByIdAsync(id);
            if (task == null) return false;

            _repo.Delete(task);
            await _repo.SaveAsync();
            return true;
        }
    }
}
