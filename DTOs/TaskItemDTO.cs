using System;

namespace TaskHub.Models.DTOs
{
public class TaskItemDTO
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime DueDate { get; set; }
    public int UserId { get; set; }
}


public class UpdateTaskDTO
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime DueDate { get; set; }
    public int UserId { get; set; }
}

public class UpdateStatusDTO
{
    public TaskStatus Status { get; set; }
}
}