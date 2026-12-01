using Microsoft.EntityFrameworkCore;
using TaskEntity = API_VargasAnaCarolina.Models.Task;

namespace API_VargasAnaCarolina.Data;
public class TasksContext(DbContextOptions<TasksContext> options) : DbContext(options)
{
    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<TaskEntity>().ToTable("Tasks", t =>
        {
            t.HasCheckConstraint("CK_Tasks_Title", "length(trim(Title)) BETWEEN 1 AND 120");
            t.HasCheckConstraint("CK_Tasks_Description", "length(Description) <= 2000");
            t.HasCheckConstraint("CK_Tasks_Status", "IsCompleted IN (0,1)");
        });
    }
}
