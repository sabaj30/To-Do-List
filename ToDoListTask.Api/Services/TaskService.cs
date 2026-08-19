using Microsoft.EntityFrameworkCore;
using ToDoListTask.Api.ExceptionHandling;
using ToDoListTask.Api.Infrastracture.Data;
using ToDoListTask.Api.Models.DTOs;
using ToDoListTask.Api.Models.Entities;

namespace ToDoListTask.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskDbContext _context;
        public TaskService(TaskDbContext context)
        {
            _context = context;
        }


        public async Task<Result<List<TaskDTO>>> GetAllAsync(CancellationToken cancellationToken)
        {
           var result = await _context.Tasks
                    .AsNoTracking()
                    .Select(t=> new TaskDTO
                    {
                        Title = t.Title,
                        Description = t.Description,
                        IsCompleted = t.IsCompleted,
                        DueDate = t.DueDate
                    })
                    .ToListAsync();

            return Result<List<TaskDTO>>.Success(result);
        }

        public async Task<Result<TaskDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
             var result = await _context.Tasks
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TaskDTO
            {
                Title = x.Title,
                Description = x.Description,
                IsCompleted = x.IsCompleted,
                DueDate = x.DueDate
            })
            .FirstOrDefaultAsync();

            return Result<TaskDTO>.Success(result);
        }

        public async Task<Result<TaskDTO>> CreateAsync(CreateTaskDTO dto, CancellationToken cancellationToken)
        {
                var task = new ToDoItem
                {
                    Id = Guid.NewGuid(),
                    Title = dto.Title,
                    Description = dto.Description,
                    IsCompleted = false,
                    DueDate = dto.DueDate
                };

                _context.Tasks.Add(task);

                await _context.SaveChangesAsync(cancellationToken);

               var result = new TaskDTO
                {
                    Title = task.Title,
                    Description = task.Description,
                    IsCompleted = task.IsCompleted,
                    DueDate = task.DueDate
                };

            return Result<TaskDTO>.Success(result);
        }

        public async Task<Result> UpdateAsync(Guid id, UpdateTaskDTO dto, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (task is null)
                return Result.Failure(Error.Validation(""));

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.IsCompleted = dto.IsCompleted;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (task is null)
                return Result.Failure(Error.Validation(""));

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
