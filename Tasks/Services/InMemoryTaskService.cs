using Tasks.Contracts;
using Tasks.Models;

namespace Tasks.Services;

public sealed class InMemoryTaskService : ITaskService
{
	private readonly Dictionary<int, TaskItem> _tasks = [];
	private readonly Lock _lock = new();
	private int _nextId;

	public IReadOnlyCollection<TaskItem> GetAll()
	{
		lock (_lock)
		{
			return _tasks.Values.OrderBy(task => task.Id).ToArray();
		}
	}

	public TaskItem? GetById(int id)
	{
		lock (_lock)
		{
			return _tasks.GetValueOrDefault(id);
		}
	}

	public TaskItem Create(SaveTaskRequest request)
	{
		lock (_lock)
		{
			var task = new TaskItem(
				++_nextId,
				request.Title.Trim(),
				request.Description?.Trim(),
				request.IsCompleted);

			_tasks.Add(task.Id, task);
			return task;
		}
	}

	public bool Update(int id, SaveTaskRequest request)
	{
		lock (_lock)
		{
			if (!_tasks.ContainsKey(id))
			{
				return false;
			}

			_tasks[id] = new TaskItem(
				id,
				request.Title.Trim(),
				request.Description?.Trim(),
				request.IsCompleted);

			return true;
		}
	}

	public bool Delete(int id)
	{
		lock (_lock)
		{
			return _tasks.Remove(id);
		}
	}
}
