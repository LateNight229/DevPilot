using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Desktop;

internal sealed partial class ProjectEditor : ObservableObject
{
    public ProjectEditor(ProjectSnapshot? project)
    {
        IsNew = project is null;
        Editable = project?.Lifecycle != ProjectLifecycle.Archived;
        Code = project?.Code ?? "";
        Name = project?.Details.Name ?? "";
        Description = project?.Details.Description ?? "";
        Tags = string.Join(", ", project?.Details.Tags ?? []);
        Value = project?.Details.ValueRating?.ToString(CultureInfo.CurrentCulture) ?? "";
        PlannedHours = project?.Details.PlannedHoursPerWeek?.ToString("R", CultureInfo.CurrentCulture) ?? "";
        ReviewDate = FormatDate(project?.Details.NextReviewDate);
        PauseReviewDate = ReviewDate;
        Lifecycle = project?.Lifecycle.ToString() ?? "Draft";
        PauseReason = project?.PauseReason ?? "";
        Goals = project?.Goals.Where(goal => goal.RetiredAt is null).ToArray() ?? [];
        if (project is not null)
        {
            var planning = ProjectPlanning.From(project);
            PlanningStatus = $"Needs Planning · Thiếu {string.Join(", ", planning.MissingFields.Select(PlanningLabel))}";
            NextAction = $"Hành động tiếp theo: Unknown. Làm rõ {PlanningLabel(planning.FieldToClarify).ToLowerInvariant()} (đề xuất lập kế hoạch).";
            PlannedHoursStatus = $"Giờ dự kiến/tuần: {(PlannedHours.Length == 0 ? "Unknown" : PlannedHours)}";
            Transitions = LifecycleOptions(project);
        }
    }

    public bool IsNew { get; }
    public bool Editable { get; }
    public bool Existing => !IsNew;
    public bool ExistingEditable => Existing && Editable;
    public bool Archived => !Editable;
    public string Lifecycle { get; }
    public string PauseReason { get; }
    public string PlanningStatus { get; } = "";
    public string NextAction { get; } = "";
    public string PlannedHoursStatus { get; } = "";
    public IReadOnlyList<ProjectGoalSnapshot> Goals { get; }
    public IReadOnlyList<LifecycleAction> Transitions { get; } = [];

    [ObservableProperty] private string code;
    [ObservableProperty] private string name;
    [ObservableProperty] private string description;
    [ObservableProperty] private string tags;
    [ObservableProperty] private string value;
    [ObservableProperty] private string plannedHours;
    [ObservableProperty] private string reviewDate;
    [ObservableProperty] private string pauseReviewDate;
    [ObservableProperty] private string reason = "";
    [ObservableProperty] private string goalTitle = "";
    [ObservableProperty] private string goalDescription = "";
    [ObservableProperty] private bool goalRequired = true;
    [ObservableProperty] private ProjectGoalSnapshot? selectedGoal;
    [ObservableProperty] private LifecycleAction? transition;

    partial void OnSelectedGoalChanged(ProjectGoalSnapshot? value)
    {
        GoalTitle = value?.Details.Title ?? "";
        GoalDescription = value?.Details.Description ?? "";
        GoalRequired = value?.Details.Required ?? true;
    }

    public ProjectDetails ReadDetails()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new PortfolioInputException("Nhập tên dự án.");
        }
        int? rating = null;
        if (!string.IsNullOrWhiteSpace(Value))
        {
            if (!int.TryParse(Value, out var number) || number is < 1 or > 5)
            {
                throw new PortfolioInputException("Giá trị phải là số nguyên từ 1 đến 5.");
            }
            rating = number;
        }
        double? hours = null;
        if (!string.IsNullOrWhiteSpace(PlannedHours))
        {
            if (!double.TryParse(PlannedHours, NumberStyles.Float, CultureInfo.CurrentCulture, out var number) ||
                !double.IsFinite(number) || number < 0)
            {
                throw new PortfolioInputException("Giờ dự kiến mỗi tuần phải là số không âm hoặc để trống.");
            }
            hours = number;
        }
        return new(Name.Trim(), Optional(Description), rating,
            Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), ReadDate(ReviewDate), hours);
    }

    public GoalDetails ReadGoal() => !string.IsNullOrWhiteSpace(GoalTitle)
        ? new(GoalTitle.Trim(), Optional(GoalDescription), GoalRequired)
        : throw new PortfolioInputException("Nhập tên mục tiêu.");

    internal static DateOnly? ReadDate(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }
        if (DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }
        throw new PortfolioInputException("Nhập ngày review theo dạng yyyy-MM-dd.");
    }

    private static string PlanningLabel(ProjectPlanningField field) => field switch
    {
        ProjectPlanningField.Goal => "Mục tiêu",
        ProjectPlanningField.Deadline => "Deadline",
        ProjectPlanningField.Milestone => "Milestone",
        ProjectPlanningField.Estimate => "Ước lượng",
        ProjectPlanningField.NextAction => "Hành động tiếp theo",
        _ => throw new ArgumentOutOfRangeException(nameof(field))
    };

    private static string FormatDate(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
    private static string? Optional(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static IReadOnlyList<LifecycleAction> LifecycleOptions(ProjectSnapshot project)
    {
        var archive = new LifecycleAction(ProjectLifecycle.Archived, "Lưu trữ",
            "Xác nhận không còn phiên đang chạy và muốn lưu trữ dự án. Dữ liệu và lịch sử được giữ lại.");
        var complete = new LifecycleAction(ProjectLifecycle.Completed, "Hoàn thành",
            "Xác nhận đã đạt mục tiêu và mọi milestone bắt buộc đã được nghiệm thu hoặc loại khỏi phạm vi theo quyết định hợp lệ.");
        return project.Lifecycle switch
        {
            ProjectLifecycle.Draft =>
                [new(ProjectLifecycle.Active, "Kích hoạt", "Xác nhận mục tiêu và đã có hành động tiếp theo hoặc hành động lập kế hoạch."), archive],
            ProjectLifecycle.Active =>
                [new(ProjectLifecycle.Paused, "Tạm dừng", "Xác nhận không còn phiên đang chạy. Dự án sẽ tạm dừng với lý do và ngày review đã nhập.", NeedsReason: true, NeedsReviewDate: true), complete, archive],
            ProjectLifecycle.Paused =>
                [new(ProjectLifecycle.Active, "Tiếp tục dự án", "Xác nhận đã rà soát phạm vi, dependency, context và capacity. Dự án cần lập lại kế hoạch."), complete, archive],
            ProjectLifecycle.Completed =>
                [new(ProjectLifecycle.Active, "Mở lại", "Xác nhận đã rà soát các milestone chịu ảnh hưởng. Lịch sử nghiệm thu được giữ lại.", NeedsReason: true), archive],
            ProjectLifecycle.Archived when project.PreviousLifecycle is { } previous =>
                [new(previous, $"Khôi phục về {previous}", previous == ProjectLifecycle.Active
                    ? "Xác nhận đã xem lại dự án và kiểm tra điều kiện trở về Active. Thao tác không tiếp tục phiên làm việc."
                    : $"Xác nhận đã xem lại dự án và muốn khôi phục về {previous}.")],
            _ => []
        };
    }

    public sealed record LifecycleAction(ProjectLifecycle Target, string Label, string Confirmation,
        bool NeedsReason = false, bool NeedsReviewDate = false);
}
