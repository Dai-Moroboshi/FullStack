using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskService.Data;
using TaskService.Models;

namespace TaskService.Controllers;

[ApiController]
public class CommentsController : ControllerBase
{
    private readonly TaskDbContext _context;

    public CommentsController(TaskDbContext context)
    {
        _context = context;
    }

    // Handles both /api/comments and /comments
    [HttpGet("api/comments")]
    [HttpGet("comments")]
    [HttpGet("api/Task/{taskId:guid}/comments")]
    public async Task<IActionResult> GetComments([FromRoute] Guid? taskId, [FromQuery(Name = "taskId")] Guid? queryTaskId)
    {
        var finalTaskId = taskId ?? queryTaskId;
        if (finalTaskId == null || finalTaskId == Guid.Empty) return Ok(new object[] { });

        var logs = await _context.WorkLogs.Where(w => w.TaskItemId == finalTaskId).ToListAsync();
        var comments = logs.Select(w => new { id = w.WorkLogId, content = w.Note, createdAt = w.LoggedAt, userId = w.MemberId });
        return Ok(comments);
    }

    [HttpPost("api/comments")]
    [HttpPost("comments")]
    [HttpPost("api/Task/{taskId:guid}/comments")]
    public async Task<IActionResult> CreateComment(Guid? taskId, [FromBody] CreateCommentDto dto)
    {
        var finalTaskId = taskId ?? dto.TaskId;
        if (finalTaskId == Guid.Empty) return BadRequest("TaskId is required");

        var log = new WorkLog
        {
            WorkLogId = Guid.NewGuid(),
            TaskItemId = finalTaskId,
            MemberId = dto.UserId ?? Guid.NewGuid(),
            Note = dto.Content,
            LoggedAt = DateTime.UtcNow
        };
        _context.WorkLogs.Add(log);
        await _context.SaveChangesAsync();
        return Ok(new { id = log.WorkLogId, content = log.Note, createdAt = log.LoggedAt, userId = log.MemberId });
    }

    [HttpDelete("api/comments/{id:guid}")]
    [HttpDelete("comments/{id:guid}")]
    public async Task<IActionResult> DeleteComment(Guid id)
    {
        var log = await _context.WorkLogs.FindAsync(id);
        if (log != null)
        {
            _context.WorkLogs.Remove(log);
            await _context.SaveChangesAsync();
        }
        return NoContent();
    }

    public class CreateCommentDto
    {
        public Guid TaskId { get; set; }
        public string Content { get; set; }
        public Guid? UserId { get; set; }
    }
}
