using System.Diagnostics;
using System.Security.Cryptography;
using ProjectOS.Application;
using ProjectOS.Domain;
using ProjectOS.Persistence;

const int port = 51842;
const string address = "http://127.0.0.1:51842";
var builder = WebApplication.CreateBuilder();
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
var smoke = args is ["--smoke-fixture"];
var test = args is ["--test-web"];
builder.WebHost.ConfigureKestrel(server => server.Listen(System.Net.IPAddress.Loopback, smoke || test ? 0 : port));
if (args is ["--verify-fixture"] or ["--migrate-fixture"])
{
    var directory = Directory.CreateTempSubdirectory("DevPilot-DP01-");
    var workspaceId = Guid.NewGuid();
    await using var fixture = CreateIsolatedStore(Path.Combine(directory.FullName, "workspace.db"));
    await fixture.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
    await SeedAsync(fixture, workspaceId);
    var report = await WorkspaceDatabase.VerifySnapshotAsync(
        Path.Combine(directory.FullName, "workspace.db"), workspaceId);
    Console.WriteLine(report);
    if (args[0] == "--migrate-fixture")
    {
        using var snapshot = System.Text.Json.JsonDocument.Parse(report);
        var output = snapshot.RootElement.GetProperty("output").GetString()!;
        Console.WriteLine(WorkspaceDatabase.MigrateFixture(Path.Combine(output, "backup"), workspaceId));
    }
    return;
}

var root = smoke ? Directory.CreateTempSubdirectory("DevPilot-smoke-").FullName :
    test ? Path.Combine(AppContext.BaseDirectory, "test-workspace") :
    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DevPilot", "DP04");
Directory.CreateDirectory(root);
using var writerLock = new FileStream(Path.Combine(root, "writer.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
var file = Path.Combine(root, "workspace.db");
if (!File.Exists(file))
    await CreateWorkspaceAsync(root, file);
WorkspaceDatabase.PrepareWebCopy(file);
var (workspace, device) = WorkspaceDatabase.ReadWebIdentity(file);
builder.Services.AddWorkspacePersistence(file, webProjects: true);
await using var app = builder.Build();
await app.Services.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
var projects = app.Services.GetRequiredService<ProjectService>();
var reader = app.Services.GetRequiredService<IProjectReader>();
var reminders = app.Services.GetRequiredService<IReminderService>();
var collector = new SourceCollector(reader, projects, reminders, workspace, device);
var session = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
var csrf = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
var host = new Uri(address).Authority;
app.Use(async (context, next) =>
{
    var request = context.Request;
    if (request.Host.Value != host ||
        (request.Headers.TryGetValue("Origin", out var origin) && origin.ToString() != "http://" + host) ||
        request.Headers["Sec-Fetch-Site"] == "cross-site" ||
        (request.Method != "GET" && (origin.ToString() != "http://" + host ||
            request.Cookies["devpilot"] != session || request.Headers["X-DevPilot-CSRF"] != csrf)))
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
app.MapGet("/api/session", async (HttpContext context, WorkspaceSettingsService settings, CancellationToken token) =>
{
    context.Response.Cookies.Append("devpilot", session,
        new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/" });
    var preferences = await settings.ReadAsync(workspace, device, token);
    return Results.Ok(new { csrf, timeZone = preferences!.TimeZone });
});
app.MapGet("/api/reminders", async (CancellationToken token) => await reminders.ScanAsync(workspace, token));
app.MapPost("/api/reminders/settings", async (ReminderSettings settings, CancellationToken token) =>
    settings.Valid ? Results.Ok(await reminders.ScanAsync(workspace, token, settings)) : Results.BadRequest());
app.MapPost("/api/reminders/{id:guid}/read", async (Guid id, CancellationToken token) =>
    await reminders.ScanAsync(workspace, token, markRead: id));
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
        project.Details.Description, project.Details.Tags, project.Details.Profile, project.Details.NextReviewDate,
        project.UpdatedAt, project.Revision, project.PauseReason, Previous = project.PreviousLifecycle?.ToString(),
        project.Leaves, project.Roadmap, project.Progress,
        Goals = project.Goals.Where(goal => goal.RetiredAt is null).Select(goal => goal.Details.Title)
    });
});
app.MapPost("/api/projects", async (ProjectInput input, CancellationToken token) =>
{
    if (input.CommandId == Guid.Empty || input.Id == Guid.Empty || input.Profile is null ||
        string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Profile.Goal))
        return Results.BadRequest("Thiếu thông tin dự án.");
    var current = await projects.ReadAsync(workspace, input.Id, token);
    var details = new ProjectDetails(input.Name.Trim(), input.Description, current?.Details.ValueRating,
        current?.Details.Tags ?? [], input.NextReviewDate, current?.Details.PlannedHoursPerWeek, input.Profile);
    ProjectChange change = input.Create
        ? new RegisterProject(input.Code, details, [new(input.Profile.Goal, null)])
        : new EditProject(details);
    return await SaveAsync(input.CommandId, input.Id, input.Revision, change, token);
});
app.MapGet("/api/projects/{id:guid}/roadmap", async (Guid id, bool? markdown, CancellationToken token) =>
{
    var project = await projects.ReadAsync(workspace, id, token);
    if (project?.Roadmap is null) return Results.NotFound();
    var json = RoadmapDocument.Export(project).Serialize();
    return markdown == true
        ? Results.Text("```json\n" + json + "\n```\n", "text/markdown")
        : Results.Text(json, "application/json");
});
app.MapPost("/api/projects/{id:guid}/roadmap/preview", async (Guid id, PreviewInput input, CancellationToken token) =>
{
    try
    {
        return Results.Ok(await reader.PreviewAsync(workspace, id, input.Document, token));
    }
    catch (ProjectWriteException error) { return Results.Conflict(error.Message); }
});
app.MapPost("/api/projects/{id:guid}/roadmap/import", async (Guid id, ImportInput input, CancellationToken token) =>
    await SaveAsync(input.CommandId, id, input.Revision, new ImportRoadmap(input.Document, input.Hash, input.Reason, input.Confirmed, input.Proof), token));
app.MapPost("/api/projects/{id:guid}/roadmap/editor-preview", async (Guid id, RoadmapInput input, CancellationToken token) =>
{
    try
    {
        return Results.Ok(await app.Services.GetRequiredService<IProjectReader>().PreviewNodeAsync(
            workspace, id, input.Revision, new SaveRoadmapNode(input.Node, input.Create), token));
    }
    catch (ProjectWriteException error) { return Results.Conflict(error.Message); }
});
app.MapPost("/api/projects/{id:guid}/roadmap", async (Guid id, RoadmapInput input, CancellationToken token) =>
    await SaveAsync(input.CommandId, id, input.Revision, new SaveRoadmapNode(input.Node, input.Create, input.Hash, input.Reason, input.Confirmed, input.Proof), token));
app.MapGet("/api/projects/{id:guid}/collector", async (Guid id, CancellationToken token) =>
{
    var sources = await reader.SourcesAsync(workspace, null, token);
    return collector.Status(id, sources.Any(s => s.ProjectId == id));
});
app.MapGet("/api/projects/{id:guid}/sources", async (Guid id, CancellationToken token) =>
    Results.Ok(new
    {
        Sources = await reader.SourcesAsync(workspace, id, token),
        Observations = await reader.ObservationsAsync(workspace, id, token)
    }));
app.MapPost("/api/projects/{id:guid}/sources", async (Guid id, SourceInput input, CancellationToken token) =>
    await SaveAsync(input.CommandId, id, input.Revision, new ConfigureSource(input.Path, input.Enabled, input.Trusted), token));
app.MapPost("/api/projects/{id:guid}/scan", async (Guid id, CancellationToken token) =>
{
    try
    {
        await collector.ScanAsync(id, token);
        return Results.Ok();
    }
    catch (ProjectWriteException error) { return Results.Conflict(error.Message); }
});
app.MapGet("/api/projects/{id:guid}/work", async (Guid id, IProjectReader reader, CancellationToken token) =>
{
    var evidence = await reader.WorkEvidenceAsync(workspace, id, token);
    var notes = await reader.ActivityAsync(workspace, id, token);
    return Results.Ok(new
    {
        Evidence = evidence,
        Manual = notes.Where(n => n.Operation == "AddActivityNote" && n.TaskId != null &&
            n.Reason?.StartsWith("Current Work · ", StringComparison.Ordinal) == true)
    });
});
app.MapGet("/api/projects/{id:guid}/activity", async (Guid id, IProjectReader reader, CancellationToken token) =>
    Results.Ok(await reader.ActivityAsync(workspace, id, token)));
app.MapPost("/api/projects/{id:guid}/activity", async (Guid id, ActivityInput input, CancellationToken token) =>
    await SaveAsync(input.CommandId, id, input.Revision, new AddActivityNote(input.TaskId, input.Text), token));
app.MapGet("/api/projects/{id:guid}/scope", async (Guid id, CancellationToken token) =>
    await app.Services.GetRequiredService<IProjectReader>().ScopeHistoryAsync(workspace, id, token));
app.MapGet("/api/projects/{id:guid}/tasks/{task:guid}/history", async (Guid id, Guid task, CancellationToken token) =>
    await app.Services.GetRequiredService<IProjectReader>().AcceptanceHistoryAsync(workspace, id, task, token));
app.MapGet("/api/projects/{id:guid}/tasks/{task:guid}/preview", async (Guid id, Guid task, string action, CancellationToken token) =>
{
    try
    {
        return Results.Ok(await app.Services.GetRequiredService<IProjectReader>()
            .PreviewScopeAsync(workspace, id, task, action, token));
    }
    catch (ProjectWriteException error) { return Results.Conflict(error.Message); }
});
app.MapPost("/api/projects/{id:guid}/tasks/{task:guid}/decision", async (Guid id, Guid task, DecisionInput input, CancellationToken token) =>
    await SaveAsync(input.CommandId, id, input.Revision,
        new TaskDecision(task, input.Action, input.Confirmed, input.Reason, input.EvidenceRef, input.PreviewHash), token));
app.MapPost("/api/projects/{id:guid}/lifecycle", async (Guid id, LifecycleInput input, CancellationToken token) =>
{
    if (!Enum.TryParse<ProjectLifecycle>(input.Target, out var target) || !Enum.IsDefined(target) ||
        !input.Confirmed)
        return Results.BadRequest("Cần xác nhận của Owner.");
    var review = new ProjectLifecycleReview(true, true, true, true, false, true, true, true,
        input.Reason, input.NextReviewDate);
    return await SaveAsync(input.CommandId, id, input.Revision, new ChangeProjectLifecycle(target, review), token);
});
async Task<IResult> SaveAsync(Guid command, Guid id, long revision, ProjectChange change, CancellationToken token)
{
    try
    {
        var receipt = await projects.SaveAsync(command,
            new ProjectWriteRequest(workspace, device, command, id, revision, change), token);
        await reminders.ScanAsync(workspace, token);
        return Results.Ok(receipt.Result);
    }
    catch (ProjectWriteException error) { return Results.Conflict(error.Message); }
    catch (CommandIdConflictException) { return Results.Conflict("Lệnh đã được sử dụng."); }
}
await reminders.ScanAsync(workspace, CancellationToken.None);
await app.StartAsync();
var scheduler = RunRemindersAsync(app.Lifetime.ApplicationStopping);
var background = collector.RunAsync(app.Lifetime.ApplicationStopping);
if (test)
{
    host = new Uri(app.Urls.Single()).Authority;
    Console.WriteLine("Test host " + host);
    await Console.In.ReadLineAsync();
    await app.StopAsync();
    return;
}
if (smoke)
{
    var url = new Uri(app.Urls.Single());
    host = url.Authority;
    using var client = new HttpClient { BaseAddress = url };
    await client.GetStringAsync("/");
    var items = await client.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/projects");
    if (items.GetArrayLength() != 0) throw new InvalidDataException("Expected empty workspace.");
    foreach (var item in items.EnumerateArray())
        await client.GetStringAsync("/api/projects/" + item.GetProperty("id").GetString());
    Console.WriteLine($"Smoke OK {url} v9");
    await app.StopAsync();
    return;
}
if (args.Contains("--open"))
    Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
await app.WaitForShutdownAsync();

async Task RunRemindersAsync(CancellationToken token)
{
    using var timer = new PeriodicTimer(TimeSpan.FromMinutes(15));
    while (await timer.WaitForNextTickAsync(token))
    {
        try { await reminders.ScanAsync(workspace, token); }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            Console.Error.WriteLine("Reminders: " + error.GetType().Name);
        }
    }
}

static async Task CreateWorkspaceAsync(string root, string file)
{
    var staging = Directory.CreateDirectory(Path.Combine(root, Guid.NewGuid().ToString("N"))).FullName;
    var workspace = Guid.NewGuid();
    var backup = Path.Combine(staging, "backup");
    await using (var provider = CreateIsolatedStore(Path.Combine(staging, "workspace.db")))
    {
        var recovery = provider.GetRequiredService<IWorkspaceRecovery>();
        await recovery.InitializeAsync();
        await InitializeSettingsAsync(provider, workspace, Guid.NewGuid());
        await recovery.BackupAsync(backup, workspace);
    }
    var copy = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
    WorkspaceDatabase.PrepareWebCopy(copy);
    var ready = Path.Combine(staging, "ready.db");
    File.Copy(copy, ready);
    File.Move(ready, file);
}

// Bootstrap and fixture stores are independent of the web host and disposed before it starts.
static ServiceProvider CreateIsolatedStore(string path)
{
#pragma warning disable ASP0000
    return new ServiceCollection().AddWorkspacePersistence(path).BuildServiceProvider();
#pragma warning restore ASP0000
}

static Task InitializeSettingsAsync(IServiceProvider services, Guid workspace, Guid device) =>
    services.GetRequiredService<WorkspaceSettingsService>().SaveAsync(Guid.NewGuid(),
        new SaveWorkspaceSettings(workspace, device, Guid.NewGuid(), 0, WorkspaceChange.InitializeSettings,
            "Asia/Ho_Chi_Minh", new(false, true, false, 6, 0x50), new RuleConfiguration()));

static async Task SeedAsync(IServiceProvider services, Guid workspace)
{
    var device = Guid.NewGuid();
    await InitializeSettingsAsync(services, workspace, device);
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

record ProjectInput(Guid CommandId, Guid Id, long Revision, bool Create, string Code, string Name,
    string? Description, DateOnly? NextReviewDate, ProjectProfile Profile);
record LifecycleInput(Guid CommandId, long Revision, string Target, bool Confirmed, string? Reason, DateOnly? NextReviewDate);
record SourceInput(Guid CommandId, long Revision, string Path, bool Enabled, bool Trusted = true);
record ActivityInput(Guid CommandId, long Revision, Guid? TaskId, string Text);
record DecisionInput(Guid CommandId, long Revision, string Action, bool Confirmed, string Reason,
    string? EvidenceRef, string? PreviewHash);
record PreviewInput(string Document);
record ImportInput(Guid CommandId, long Revision, string Document, string Hash, string Reason, bool Confirmed, string? Proof);
record RoadmapInput(Guid CommandId, long Revision, bool Create, RoadmapNode Node,
    string? Hash, string? Reason, bool Confirmed, string? Proof);
