namespace TaskManagement.Blazor.Services;

public sealed class ToastService {
    public event Action<string, bool>? Changed;
    public void Show(string message, bool success = true) => Changed ?.Invoke(message, success);
}
