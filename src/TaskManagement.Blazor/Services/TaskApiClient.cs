using System.Net.Http.Json;
using TaskManagement.Blazor.Models;

namespace TaskManagement.Blazor.Services;

public sealed class TaskApiClient(HttpClient httpClient)
{
    public async Task<ApiResult<IReadOnlyList<TaskModel>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<ApiResult<IReadOnlyList<TaskModel>>>(
            "tasks",
            cancellationToken) ?? Failure<IReadOnlyList<TaskModel>>();
    }

    public async Task<ApiResult<TaskModel>> GetAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync($"tasks/{id}", cancellationToken);
        return await ReadAsync<TaskModel>(response, cancellationToken);
    }

    public Task<ApiResult<TaskModel>> CreateAsync(
        TaskInputModel model,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<TaskModel>(HttpMethod.Post, "tasks", model, cancellationToken);
    }

    public Task<ApiResult<TaskModel>> UpdateAsync(
        Guid id,
        TaskInputModel model,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<TaskModel>(HttpMethod.Put, $"tasks/{id}", model, cancellationToken);
    }

    public async Task<ApiResult<TaskModel>> SetCompletedAsync(
        Guid id,
        bool isCompleted,
        CancellationToken cancellationToken = default)
    {
        var action = isCompleted ? "complete" : "uncomplete";
        var response = await httpClient.PatchAsync(
            $"tasks/{id}/{action}",
            null,
            cancellationToken);

        return await ReadAsync<TaskModel>(response, cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"tasks/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpMethod method,
        string requestUri,
        object body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, requestUri)
        {
            Content = JsonContent.Create(body)
        };
        var response = await httpClient.SendAsync(request, cancellationToken);
        return await ReadAsync<T>(response, cancellationToken);
    }

    private static async Task<ApiResult<T>> ReadAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        return await response.Content.ReadFromJsonAsync<ApiResult<T>>(
            cancellationToken: cancellationToken) ?? Failure<T>();
    }

    private static ApiResult<T> Failure<T>() => new()
    {
        Error = "The API returned an invalid response."
    };
}
