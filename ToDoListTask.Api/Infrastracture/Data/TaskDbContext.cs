using Microsoft.EntityFrameworkCore;
using ToDoListTask.Api.Models.Entities;


namespace ToDoListTask.Api.Infrastracture.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options)
            : base(options)
        {
        }

        public DbSet<ToDoItem> Tasks { get; set; }
    }
}
