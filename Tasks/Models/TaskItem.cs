namespace Tasks.Models;

public sealed record TaskItem(
	int Id,
	string Title,
	string? Description,
	bool IsCompleted);
