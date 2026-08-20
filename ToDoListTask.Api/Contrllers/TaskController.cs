using Microsoft.AspNetCore.Mvc;
using ToDoListTask.Api.ExceptionHandling;
using ToDoListTask.Api.Models.DTOs;
using ToDoListTask.Api.Services;

namespace ToDoListTask.Api.Contrllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTaskDTO input,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _taskService.CreateAsync(
                    input,
                    cancellationToken);

                return result.IsSuccess
                    ? Ok(result)
                    : result.Errors.First().GetResponse();
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    Result.Failure(Error.ServerError(ex.Message)));
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateTaskDTO input,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _taskService.UpdateAsync(
                    id,
                    input,
                    cancellationToken);

                return result.IsSuccess
                    ? NoContent()
                    : result.Errors.First().GetResponse();
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    Result.Failure(Error.ServerError(ex.Message)));
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _taskService.DeleteAsync(
                    id,
                    cancellationToken);

                return result.IsSuccess
                    ? Ok()
                    : result.Errors.First().GetResponse();
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    Result.Failure(Error.ServerError(ex.Message)));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _taskService.GetAllAsync(
                    cancellationToken);

                return result.Match<IActionResult>(
                    onSuccess: value => Ok(value),
                    onFailure: errors => errors.First().GetResponse());
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    Result.Failure(Error.ServerError(ex.Message)));
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _taskService.GetByIdAsync(
                    id,
                    cancellationToken);

                return result.Match<IActionResult>(
                    onSuccess: value => Ok(value),
                    onFailure: errors => errors.First().GetResponse());
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    Result.Failure(Error.ServerError(ex.Message)));
            }
        }
    }
}
