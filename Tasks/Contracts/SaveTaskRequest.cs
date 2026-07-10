using System.ComponentModel.DataAnnotations;

namespace Tasks.Contracts;

public sealed class SaveTaskRequest
{
	[Required]
	[StringLength(200)]
	public string Title { get; init; } = string.Empty;

	[StringLength(1000)]
	public string? Description { get; init; }

	public bool IsCompleted { get; init; }
}
