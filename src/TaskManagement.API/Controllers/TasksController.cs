using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Features.Tasks;
using TaskManagement.Application.Results;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("tasks")]
public sealed class TasksController(ISender sender) : ControllerBase
{
    private const string GetTaskByIdRouteName = "GetTaskById";

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] bool? completed,
        CancellationToken cancellationToken)
    {
        var result = completed switch
        {
            true => await sender.Send(
                new GetCompletedTasksQuery(),
                cancellationToken),

            false => await sender.Send(
                new GetPendingTasksQuery(),
                cancellationToken),

            null => await sender.Send(
                new GetTasksQuery(),
                cancellationToken)
        };

        return Ok(result);
    }

    [HttpGet("{id:guid}", Name = GetTaskByIdRouteName)]
    public async Task<IActionResult> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetTaskByIdQuery(id),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        CreateTaskDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateTaskCommand(request),
            cancellationToken);

        if (!result.Succeeded)
        {
            return ValidationResult(result);
        }

        return CreatedAtRoute(
            GetTaskByIdRouteName,
            new { id = result.Value!.Id },
            result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        UpdateTaskDto request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateTaskCommand(id, request),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DeleteTaskCommand(id),
            cancellationToken);

        return result.Succeeded
            ? NoContent()
            : NotFound(result);
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> CompleteAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CompleteTaskCommand(id),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpPatch("{id:guid}/uncomplete")]
    public async Task<IActionResult> UncompleteAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CompleteTaskCommand(id, false),
            cancellationToken);

        return ToActionResult(result);
    }

    private IActionResult ToActionResult<T>(Result<T> result)
    {
        if (result.Succeeded)
        {
            return Ok(result);
        }

        return result.ValidationErrors is not null
            ? BadRequest(result)
            : NotFound(result);
    }

    private IActionResult ValidationResult<T>(Result<T> result)
    {
        return result.ValidationErrors is not null
            ? BadRequest(result)
            : UnprocessableEntity(result);
    }
}