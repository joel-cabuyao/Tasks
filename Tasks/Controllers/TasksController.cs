using Microsoft.AspNetCore.Mvc;
using Tasks.Contracts;
using Tasks.Models;
using Tasks.Services;

namespace Tasks.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController(ITaskService taskService) : ControllerBase
{
	[HttpGet]
	public ActionResult<IReadOnlyCollection<TaskItem>> GetAll() => Ok(taskService.GetAll());

	[HttpGet("{id:int}")]
	public ActionResult<TaskItem> GetById(int id)
	{
		var task = taskService.GetById(id);
		return task is null ? NotFound() : Ok(task);
	}

	[HttpPost]
	public ActionResult<TaskItem> Create(SaveTaskRequest request)
	{
		var task = taskService.Create(request);
		return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
	}

	[HttpPut("{id:int}")]
	public IActionResult Update(int id, SaveTaskRequest request) =>
		taskService.Update(id, request) ? NoContent() : NotFound();

	[HttpDelete("{id:int}")]
	public IActionResult Delete(int id) =>
		taskService.Delete(id) ? NoContent() : NotFound();
}
