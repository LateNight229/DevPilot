using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Desktop;

internal sealed partial class PortfolioViewModel(
    ProjectService projects, Guid workspaceId, Guid deviceId, Func<string, bool> confirm) : ObservableObject
{
    private IReadOnlyList<PortfolioProject> all = [];
    private ProjectSnapshot? current;
    private bool creating;

    [ObservableProperty] private bool busy;
    [ObservableProperty] private string message = "";
    [ObservableProperty] private string search = "";
    [ObservableProperty] private LifecycleOption filter = new("Tất cả", null);
    [ObservableProperty] private IReadOnlyList<PortfolioProject> rows = [];
    [ObservableProperty] private PortfolioProject? selected;
    [ObservableProperty] private string route = "";
    [ObservableProperty] private ProjectEditor? editor;

    public IReadOnlyList<LifecycleOption> Filters { get; } =
        [new("Tất cả", null), .. Enum.GetValues<ProjectLifecycle>().Select(value => new LifecycleOption(value.ToString(), value))];

    partial void OnSearchChanged(string value) => ApplyFilter();
    partial void OnFilterChanged(LifecycleOption value) => ApplyFilter();

    private void ApplyFilter()
    {
        var term = Search.Trim();
        Rows = all.Where(row =>
            (Filter?.Value is null || Filter.Value == row.Lifecycle) &&
            (row.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
             row.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
             row.Tags.Any(tag => tag.Contains(term, StringComparison.CurrentCultureIgnoreCase)))).ToArray();
    }

    [RelayCommand]
    private Task RefreshAsync() => RunAsync(async () =>
    {
        await ReloadListAsync();
        if (current is not null)
        {
            await LoadAsync(current.Id);
        }
    });

    private async Task ReloadListAsync()
    {
        all = await projects.ListAsync(workspaceId);
        ApplyFilter();
    }

    [RelayCommand]
    private void NewProject()
    {
        current = null;
        creating = true;
        Editor = new ProjectEditor(null);
        Message = "";
    }

    [RelayCommand]
    private Task OpenSelectedAsync() => Selected is { } row ? RunAsync(() => LoadAsync(row.Id)) : Task.CompletedTask;

    [RelayCommand]
    private Task OpenLinkAsync() => RunAsync(async () =>
    {
        ClearDetail();
        const string prefix = "/projects/";
        var path = Route.Trim();
        if (!path.StartsWith(prefix, StringComparison.Ordinal) ||
            !Guid.TryParseExact(path[prefix.Length..], "D", out var id) || id == Guid.Empty)
        {
            Message = "Liên kết không hợp lệ. Dùng /projects/ theo sau là UUID dự án.";
            return;
        }
        await LoadAsync(id);
    });

    private void ClearDetail()
    {
        current = null;
        creating = false;
        Editor = null;
    }

    private async Task LoadAsync(Guid id)
    {
        ClearDetail();
        var project = await projects.ReadAsync(workspaceId, id);
        if (project is null)
        {
            Message = "Không tìm thấy dự án trong workspace này.";
            return;
        }
        current = project;
        Route = $"/projects/{id:D}";
        Editor = new ProjectEditor(project);
    }

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (Editor is not { Editable: true } form)
        {
            return;
        }
        var details = form.ReadDetails();
        if (creating)
        {
            if (string.IsNullOrWhiteSpace(form.Code))
            {
                throw new PortfolioInputException("Nhập mã dự án.");
            }
            var goals = string.IsNullOrWhiteSpace(form.GoalTitle) ? Array.Empty<GoalDetails>() : [form.ReadGoal()];
            await WriteAsync(new RegisterProject(form.Code, details, goals), Guid.NewGuid(), 0);
        }
        else if (current is { } project)
        {
            await WriteAsync(new EditProject(details), project.Id, project.Revision);
        }
    });

    [RelayCommand]
    private Task SaveGoalAsync() => ChangeGoalAsync(retire: false);

    [RelayCommand]
    private Task RetireGoalAsync() => ChangeGoalAsync(retire: true);

    private Task ChangeGoalAsync(bool retire) => RunAsync(async () =>
    {
        if (current is not { } project || Editor is not { Editable: true } form)
        {
            return;
        }

        var goal = form.SelectedGoal;
        ProjectChange change;
        if (retire)
        {
            if (goal is null || !confirm("Ngừng áp dụng mục tiêu đã chọn? Lịch sử mục tiêu được giữ lại."))
            {
                return;
            }
            change = new RetireProjectGoal(goal.Id, goal.Revision);
        }
        else
        {
            var details = form.ReadGoal();
            change = goal is null ? new AddProjectGoal(details) : new EditProjectGoal(goal.Id, goal.Revision, details);
        }
        await WriteAsync(change, project.Id, project.Revision);
        if (Editor is { } refreshed)
        {
            refreshed.Name = form.Name;
            refreshed.Description = form.Description;
            refreshed.Tags = form.Tags;
            refreshed.Value = form.Value;
            refreshed.ReviewDate = form.ReviewDate;
            refreshed.PlannedHours = form.PlannedHours;
        }
    });

    private async Task WriteAsync(ProjectChange change, Guid id, long revision)
    {
        var receipt = await projects.SaveAsync(Guid.NewGuid(),
            new ProjectWriteRequest(workspaceId, deviceId, Guid.NewGuid(), id, revision, change));
        // Clear the prior revision immediately after commit, even if a subsequent read fails.
        ClearDetail();
        Route = $"/projects/{id:D}";
        await LoadAsync(id);
        await ReloadListAsync();
        Message = receipt.Result.GetProperty("ReplanRequested").GetBoolean()
            ? "Đã lưu. Cần lập lại kế hoạch cho dự án."
            : "Đã lưu.";
    }

    private async Task RunAsync(Func<Task> operation)
    {
        if (Busy)
        {
            return;
        }
        Busy = true;
        Message = "Đang xử lý…";
        try
        {
            await operation();
            if (Message == "Đang xử lý…")
            {
                Message = "";
            }
        }
        catch (PortfolioInputException error)
        {
            Message = error.Message;
        }
        catch (ProjectWriteException)
        {
            Message = "Không lưu được. Kiểm tra mã trùng, điều kiện lifecycle hoặc tải lại nếu dữ liệu đã thay đổi.";
        }
        catch (Exception)
        {
            Message = "Không thể hoàn tất thao tác. Tải lại danh sách và mở lại dự án để kiểm tra trạng thái đã lưu.";
        }
        finally
        {
            Busy = false;
        }
    }

    public sealed record LifecycleOption(string Label, ProjectLifecycle? Value);
}

internal sealed class PortfolioInputException(string message) : Exception(message);
