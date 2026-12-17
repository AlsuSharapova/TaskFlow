using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Dtos;
using TaskFlow.Models;

namespace TaskFlow.Services;

public class TodoService : ITodoService {
    private readonly AppDbContext _context;

    public TodoService(AppDbContext context) {
        _context = context;
    }

    public async Task<List<TodoResponseDto>> GetAllAsync() {
        var items = await _context.TodoItems
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<TodoResponseDto?> GetByIdAsync(int id) {
        var item = await _context.TodoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        return item is null ? null : ToDto(item);
    }

    public async Task<TodoResponseDto> CreateAsync(CreateTodoDto dto) {
        var item = new TodoItem {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate
        };

        _context.TodoItems.Add(item);
        await _context.SaveChangesAsync();

        return ToDto(item);
    }

    public async Task<bool> UpdateAsync(int id, UpdateTodoDto dto) {
        var item = await _context.TodoItems.FindAsync(id);
        if (item is null) return false;

        item.Title = dto.Title;
        item.Description = dto.Description;
        item.Priority = dto.Priority;
        item.DueDate = dto.DueDate;
        item.IsCompleted = dto.IsCompleted;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) {
        var item = await _context.TodoItems.FindAsync(id);
        if (item is null) return false;

        _context.TodoItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    private static TodoResponseDto ToDto(TodoItem item) => new() {
        Id = item.Id,
        Title = item.Title,
        Description = item.Description,
        IsCompleted = item.IsCompleted,
        Priority = item.Priority,
        DueDate = item.DueDate,
        CreatedAt = item.CreatedAt
    };
}