using TaskManager.API.Exceptions;
using TaskManager.Communication.Enums;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.API.Managers;

public class TaskService
{
    private static readonly List<TaskResponse> _tasks = new List<TaskResponse>
    {
        new TaskResponse { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Setup project structure", Priority = PriorityType.High, Status = TaskStatuses.Completed },
        new TaskResponse { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Implement authentication", Priority = PriorityType.High, Status = TaskStatuses.InProgress },
        new TaskResponse { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Write unit tests", Priority = PriorityType.Medium, Status = TaskStatuses.Pending },
        new TaskResponse { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Update documentation", Priority = PriorityType.Low, Status = TaskStatuses.Pending },
    };

    public TaskResponse CreateTask(TaskRequest request)
    {
        var task = new TaskResponse
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Priority = request.Priority,
            Status = request.Status,
        };

        _tasks.Add(task);

        return task;
    }

    public TaskResponse GetTaskById(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            throw new NotFoundException($"Task with id '{id}' was not found.");

        return task;
    }

    public TasksResponseList GetAllTasks()
    {
        return new TasksResponseList { Tasks = _tasks };
    }

    public TaskResponse UpdateTask(Guid id, TaskRequest request)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            throw new NotFoundException($"Task with id '{id}' was not found.");

        task.Name = request.Name;
        task.Priority = request.Priority;
        task.Status = request.Status;

        return task;
    }

    public void DeleteTask(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            throw new NotFoundException($"Task with id '{id}' was not found.");

        _tasks.Remove(task);
    }
}
