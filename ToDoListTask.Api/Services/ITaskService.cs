using ToDoListTask.Api.ExceptionHandling;
using ToDoListTask.Api.Models.DTOs;

namespace ToDoListTask.Api.Services
{
    public interface ITaskService
    {
        public Task<Result<List<TaskDTO>>> GetAllAsync(CancellationToken cancellationToken);
        public Task<Result<TaskDTO>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        public Task<Result<TaskDTO>> CreateAsync(CreateTaskDTO dto, CancellationToken cancellationToken);
        public Task<Result> UpdateAsync(Guid id, UpdateTaskDTO dto, CancellationToken cancellationToken);
        public Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
