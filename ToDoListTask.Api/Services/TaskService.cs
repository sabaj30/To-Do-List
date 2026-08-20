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
                    .ToListAsync(cancellationToken);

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
            .FirstOrDefaultAsync(cancellationToken);

            if (result == null) 
            {
                return Result<TaskDTO>.Failure(Error.NotFound("تسکی با این شناسه وجود ندارد"));
            }
            return Result<TaskDTO>.Success(result);
        }

        public async Task<Result<TaskDTO>> CreateAsync(CreateTaskDTO dto, CancellationToken cancellationToken)
        {
            if (dto.Title is null) 
            {
                return Result<TaskDTO>.Failure(Error.Validation("عنوان تسک الزامی است."));
            }
            if (!dto.DueDate.HasValue)
            {
                return Result<TaskDTO>.Failure(Error.Validation("تاریخ انجام تسک الزامی است."));
            }

            if (dto.DueDate.Value < DateTime.Now)
            {
                return Result<TaskDTO>.Failure(Error.Validation("تاریخ انجام تسک نمی‌تواند در گذشته باشد."));
            }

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
            var task = await _context.Tasks
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (task is null)
            {
                return Result.Failure(Error.NotFound("تسکی با این شناسه وجود ندارد"));
            }

            if (dto.Title is not null)
                task.Title = dto.Title;

            if (dto.Description is not null)
                task.Description = dto.Description;

            if (dto.IsCompleted.HasValue)
                task.IsCompleted = dto.IsCompleted.Value;

            if (dto.DueDate.HasValue)
                task.DueDate = dto.DueDate.Value;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (task is null)
                return Result.Failure(Error.Validation("تسکی با این شناسه وجود ندارد"));

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
