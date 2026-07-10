using Tasks.Contracts;
using Tasks.Models;

namespace Tasks.Services;

public interface ITaskService
{
	IReadOnlyCollection<TaskItem> GetAll();
	TaskItem? GetById(int id);
	TaskItem Create(SaveTaskRequest request);
	bool Update(int id, SaveTaskRequest request);
	bool Delete(int id);
}
