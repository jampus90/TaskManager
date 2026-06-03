using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Managers;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TaskController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult CreateTask([FromBody] TaskRequest request)
    {
        var taskManager = new TaskService();

        var response = taskManager.CreateTask(request);

        return Created(string.Empty, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(TasksResponseList), StatusCodes.Status200OK)]
    public IActionResult GetAllTasks()
    {
        var taskManager = new TaskService();

        var response = taskManager.GetAllTasks();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult GetTaskById([FromRoute] Guid id)
    {
        var taskManager = new TaskService();

        var response = taskManager.GetTaskById(id);

        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult UpdateTask([FromRoute] Guid id, [FromBody] TaskRequest request)
    {
        var taskManager = new TaskService();

        var response = taskManager.UpdateTask(id, request);

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult DeleteTask([FromRoute] Guid id)
    {
        var taskManager = new TaskService();

        taskManager.DeleteTask(id);

        return NoContent();
    }
}
