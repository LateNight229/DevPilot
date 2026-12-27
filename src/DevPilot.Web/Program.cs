using System.Diagnostics;
using ProjectOS.Application;
using ProjectOS.Domain;
using ProjectOS.Persistence;

const int port = 51841;
const string address = "http://127.0.0.1:51841";
var builder = WebApplication.CreateBuilder();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
var smoke = args is ["--smoke-fixture"];
builder.WebHost.ConfigureKestrel(server => server.Listen(System.Net.IPAddress.Loopback, smoke ? 0 : port));
var directory = Directory.CreateTempSubdirectory("DevPilot-DP01-");
builder.Services.AddWorkspacePersistence(Path.Combine(directory.FullName, "workspace.db"));
await using var app = builder.Build();
var workspace = Guid.NewGuid();
var projects = app.Services.GetRequiredService<ProjectService>();
await app.Services.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
await SeedAsync(app.Services, workspace);
if (args is ["--verify-fixture"] or ["--migrate-fixture"])
{
    var report = await WorkspaceDatabase.VerifySnapshotAsync(
        Path.Combine(directory.FullName, "workspace.db"), workspace);
    Console.WriteLine(report);
    if (args[0] == "--migrate-fixture")
    {
        using var snapshot = System.Text.Json.JsonDocument.Parse(report);
        var output = snapshot.RootElement.GetProperty("output").GetString()!;
        Console.WriteLine(WorkspaceDatabase.MigrateFixture(Path.Combine(output, "backup"), workspace));
    }
    return;
}

var host = "127.0.0.1:51841";
app.Use(async (context, next) =>
{
    var request = context.Request;
    if (request.Host.Value != host ||
        (request.Headers.TryGetValue("Origin", out var origin) && origin.ToString() != "http://" + host) ||
        request.Headers["Sec-Fetch-Site"] == "cross-site")
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    context.Response.Headers.ContentSecurityPolicy =
        "default-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers.CacheControl = "no-store";
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapGet("/api/projects", async (CancellationToken token) =>
    (await projects.ListAsync(workspace, token)).Select(project => new
    {
        project.Id, project.Name, project.Code, State = project.Lifecycle.ToString()
    }));
app.MapGet("/api/projects/{id:guid}", async (Guid id, CancellationToken token) =>
{
    var project = await projects.ReadAsync(workspace, id, token);
    return project is null ? Results.NotFound() : Results.Ok(new
    {
        project.Id, project.Details.Name, project.Code, State = project.Lifecycle.ToString(),
        project.Details.Description, project.Details.Tags,
        Goals = project.Goals.Where(goal => goal.RetiredAt is null).Select(goal => goal.Details.Title)
    });
});
await app.StartAsync();
if (smoke)
{
    var url = new Uri(app.Urls.Single());
    host = url.Authority;
    using var client = new HttpClient { BaseAddress = url };
    await client.GetStringAsync("/");
    var items = await client.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/projects");
    if (items.GetArrayLength() != 3) throw new InvalidDataException("Fixture project count.");
    foreach (var item in items.EnumerateArray())
        await client.GetStringAsync("/api/projects/" + item.GetProperty("id").GetString());
    Console.WriteLine($"Smoke OK {url} 3 projects");
    await app.StopAsync();
    return;
}
if (args.Contains("--open"))
    Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
await app.WaitForShutdownAsync();

static async Task SeedAsync(IServiceProvider services, Guid workspace)
{
    var device = Guid.NewGuid();
    await services.GetRequiredService<WorkspaceSettingsService>().SaveAsync(Guid.NewGuid(),
        new SaveWorkspaceSettings(workspace, device, Guid.NewGuid(), 0, WorkspaceChange.InitializeSettings,
            "Asia/Ho_Chi_Minh", new(false, true, false, 6, 0x50), new RuleConfiguration()));
    var projects = services.GetRequiredService<ProjectService>();
    foreach (var sample in new[]
    {
        ("DP", "DevPilot", "Quản lý nhiều dự án cá nhân trên máy local.", "Theo dõi tiến độ theo task đã nghiệm thu", "Quản lý dự án"),
        ("QSA", "Quant Signal Advisor", "Tổng hợp tín hiệu và kết quả thử nghiệm chiến lược.", "Đối chiếu kết quả theo từng kịch bản", "Phân tích"),
        ("WEB", "Storefront", "Chuẩn bị danh mục và trang giới thiệu sản phẩm.", "Hoàn thiện nội dung danh mục", "Website")
    })
    {
        var (code, name, description, goal, tag) = sample;
        var id = Guid.NewGuid();
        var details = new ProjectDetails(name, description, 4, [tag], DateOnly.FromDateTime(DateTime.Today.AddDays(7)));
        await projects.SaveAsync(Guid.NewGuid(), new ProjectWriteRequest(workspace, device, Guid.NewGuid(),
            id, 0, new RegisterProject(code, details, [new(goal, null)])));
        if (code == "WEB") continue;
        var review = new ProjectLifecycleReview(OwnerConfirmed: true, GoalsConfirmed: true, HasNextOrPlanningAction: true);
        await projects.SaveAsync(Guid.NewGuid(), new ProjectWriteRequest(workspace, device, Guid.NewGuid(),
            id, 0, new ChangeProjectLifecycle(ProjectLifecycle.Active, review)));
    }
}
