using Microsoft.EntityFrameworkCore;
using TaskEntity = TaskManager.Models.Task;
using TaskManager.Models;

namespace TaskManager.Database
{
    public class TaskManagerContext : DbContext
    {
        public TaskManagerContext(DbContextOptions<TaskManagerContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<StatusValue> StatusValues { get; set; }
        public DbSet<PriorityValue> PriorityValues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed StatusValues
            modelBuilder.Entity<StatusValue>().HasData(
                new StatusValue { Id = 1, Name = "Pending" },
                new StatusValue { Id = 2, Name = "Active" },
                new StatusValue { Id = 3, Name = "In Testing" },
                new StatusValue { Id = 4, Name = "Done" }
            );

            // Seed PriorityValues
            modelBuilder.Entity<PriorityValue>().HasData(
                new PriorityValue { Id = 1, Name = "Low" },
                new PriorityValue { Id = 2, Name = "Medium" },
                new PriorityValue { Id = 3, Name = "High" },
                new PriorityValue { Id = 4, Name = "Critical" }
            );
        }
    }
}
