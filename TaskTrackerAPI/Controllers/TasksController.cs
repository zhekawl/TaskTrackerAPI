using Microsoft.AspNetCore.Mvc;
using TaskTrackerAPI.Models;
using TaskTrackerAPI.Services;

namespace TaskTrackerAPI.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(ITaskRepository repository, ILogger<TasksController> logger) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(repository.GetAll());

    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] CreateBugRequest request)
    {
        var task = new BugReportTask
        {
            Title = request.Title,
            SeverityLevel = request.SeverityLevel
        };

        task.OnTaskCompleted += HandleTaskCompleted;
        repository.Add(task);

        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    [HttpPost("feature")]
    public IActionResult CreateFeature([FromBody] CreateFeatureRequest request)
    {
        var task = new FeatureRequestTask
        {
            Title = request.Title,
            EstimatedHours = request.EstimatedHours
        };

        task.OnTaskCompleted += HandleTaskCompleted;
        repository.Add(task);

        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    [HttpPut("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = repository.GetById(id);
        if (task is null) return NotFound();

        task.OnTaskCompleted += HandleTaskCompleted;
        task.CompleteTask();

        return NoContent();
    }

    private void HandleTaskCompleted(BaseTask task)
    {
        logger.LogInformation("Task completed: [{Type}] {Id} - {Title}",
            task.GetType().Name, task.Id, task.Title);
    }
}

public record CreateBugRequest(string Title, SeverityLevel SeverityLevel);
public record CreateFeatureRequest(string Title, double EstimatedHours);
