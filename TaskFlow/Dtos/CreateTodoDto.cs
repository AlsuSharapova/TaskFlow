using System.ComponentModel.DataAnnotations;
using TaskFlow.Models;

namespace TaskFlow.Dtos;

public class CreateTodoDto {
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [EnumDataType(typeof(TodoPriority))]
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    public DateTime? DueDate { get; set; }
}