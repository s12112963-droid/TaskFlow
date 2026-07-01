using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
namespace TaskFlow.Infrastructure.Data;

public class TaskFlowDbContext : DbContext
{
    public TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options)
        : base(options)
    {
    }
    public DbSet<User> Users { get; set; }

    public DbSet<Project> Projects { get; set; }

    public DbSet<TaskItem> Tasks { get; set; }

    public DbSet<TaskComment> TaskComments { get; set; }

    public DbSet<Label> Labels { get; set; }

    public DbSet<TaskLabel> TaskLabels { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskLabel>()
            .HasKey(tl => new { tl.TaskItemId, tl.LabelId });

        modelBuilder.Entity<TaskComment>()
    .HasOne(tc => tc.User)
    .WithMany(u => u.Comments)
    .HasForeignKey(tc => tc.UserId)
    .OnDelete(DeleteBehavior.Restrict);

    }



}
