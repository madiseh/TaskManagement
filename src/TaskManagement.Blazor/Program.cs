using TaskManagement.Blazor.Components;
using TaskManagement.Blazor.Services;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5102");
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpClient<TaskApiClient>(c => c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));
builder.Services.AddScoped<ToastService>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error", true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
await app.RunAsync();
