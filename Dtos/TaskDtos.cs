using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.Dtos;

public class CreateTaskDto
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class UpdateTaskDto
{
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }
}