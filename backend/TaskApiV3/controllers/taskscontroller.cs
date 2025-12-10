using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskApiV3.Data;
using TaskApiV3.Models;
using TaskApiV3.DTOs;

namespace TaskApiV3.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly AppDbContext _db;

    public TaskController(AppDbContext db)
    {
        _db = db;
    }

    // Obtener userId desde el token
    private int GetUserId()
    {
        return int.Parse(User.Claims.First(c => c.Type == "uid").Value);
    }

    // Convertir TaskItem a TaskDto
    private TaskDto ToDto(TaskItem task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsDone = task.IsDone,
            CreatedAt = task.CreatedAt,
            Deadline = task.Deadline,
            PriorityLevel = (int)task.PriorityLevel,
            IsArchived = task.IsArchived,
            UserId = task.UserId,
            UserName = task.User?.Username ?? ""
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetMyTasks()
    {
        var userId = GetUserId();

        var tasks = await _db.Tasks
            .Include(t => t.User)
            .Where(t => t.UserId == userId)
            .ToListAsync();

        var taskDtos = tasks.Select(t => ToDto(t));
        return Ok(taskDtos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await _db.Tasks.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return NotFound();
        if (task.UserId != GetUserId())
            return Unauthorized("No puedes acceder a una tarea que no es tuya.");

        return Ok(ToDto(task));
    }

    [HttpGet("all")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAllTasks()
    {
        var tasks = await _db.Tasks.Include(t => t.User).ToListAsync();
        return Ok(tasks.Select(t => ToDto(t)));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateTaskDto dto)
    {
        var userId = GetUserId();

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            IsDone = dto.IsDone,
            Deadline = dto.Deadline,
            PriorityLevel = (Priority)dto.PriorityLevel,
            Tags = dto.Tags ?? new List<string>(),
            CreatedAt = DateTime.UtcNow,
            UserId = userId,
            IsArchived = false
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        await _db.Entry(task).Reference(t => t.User).LoadAsync();
        return Ok(ToDto(task));
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskItem updated)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();
        if (task.UserId != GetUserId())
            return Unauthorized("No puedes modificar esta tarea.");

        task.Title = updated.Title;
        task.Description = updated.Description;
        task.IsDone = updated.IsDone;
        task.Tags = updated.Tags;
        task.PriorityLevel = updated.PriorityLevel;
        task.Deadline = updated.Deadline;

        await _db.SaveChangesAsync();

        await _db.Entry(task).Reference(t => t.User).LoadAsync();
        return Ok(ToDto(task));
    }

    [HttpPatch("toggle/{id:int}")]
    public async Task<IActionResult> ToggleDone(int id)
    {
        var userId = GetUserId();
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task == null) return NotFound();

        task.IsDone = !task.IsDone;
        await _db.SaveChangesAsync();

        await _db.Entry(task).Reference(t => t.User).LoadAsync();
        return Ok(ToDto(task));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();
        if (task.UserId != GetUserId())
            return Unauthorized("No puedes eliminar esta tarea.");

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id}/archive")]
    public async Task<IActionResult> ToggleArchive(int id)
    {
        var userId = GetUserId();
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task == null) return NotFound();

        task.IsArchived = !task.IsArchived;
        await _db.SaveChangesAsync();

        await _db.Entry(task).Reference(t => t.User).LoadAsync();
        return Ok(ToDto(task));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        var userId = GetUserId();
        var tasks = await _db.Tasks
            .Include(t => t.User)
            .Where(t => t.UserId == userId && t.Title.Contains(q))
            .ToListAsync();

        var taskDtos = tasks.Select(t => ToDto(t));
        return Ok(taskDtos);
    }
}
