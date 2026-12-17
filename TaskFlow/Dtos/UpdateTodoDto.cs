namespace TaskFlow.Dtos;

public class UpdateTodoDto : CreateTodoDto {
    public bool IsCompleted { get; set; }
}