using API_VargasAnaCarolina.Contracts;
using API_VargasAnaCarolina.Data;
using API_VargasAnaCarolina.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskEntity = API_VargasAnaCarolina.Models.Task;

namespace API_VargasAnaCarolina.Controllers;
[ApiController, Route("api/tasks"), ServiceFilter(typeof(StaticTokenFilter))]
[Produces("application/json")]
public class TasksController(TasksContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskEntity>>> GetAll(CancellationToken ct) => Ok(await db.Tasks.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync(ct));
    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<TaskEntity>> GetById(int id, CancellationToken ct)
    {
        var task = await db.Tasks.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct);
        return task == null ? Missing() : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskEntity>> Create(TaskInput input, CancellationToken ct)
    {
        var task = new TaskEntity
        {
            Title = input.Title.Trim(),
            Description = (input.Description ?? "").Trim(),
            IsCompleted = input.IsCompleted!.Value
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Update(int id, TaskInput input, CancellationToken ct)
    {
        var task = await db.Tasks.FindAsync(new object[] { id }, ct);
        if (task == null)
            return Missing();
        task.Title = input.Title.Trim();
        task.Description = (input.Description ?? "").Trim();
        task.IsCompleted = input.IsCompleted!.Value;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPatch("{id:int:min(1)}/status")]
    public async Task<ActionResult<TaskEntity>> UpdateStatus(int id, TaskStatusInput input, CancellationToken ct)
    {
        var task = await db.Tasks.FindAsync(new object[] { id }, ct);
        if (task == null)
            return Missing();
        task.IsCompleted = input.IsCompleted!.Value;
        await db.SaveChangesAsync(ct);
        return Ok(task);
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var task = await db.Tasks.FindAsync(new object[] { id }, ct);
        if (task == null)
            return Missing();
        db.Tasks.Remove(task);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private ObjectResult Missing() => Problem(statusCode: 404, title: "Tarea no encontrada", detail: "La tarea ya no existe. Actualice la lista e intente nuevamente.");
}
