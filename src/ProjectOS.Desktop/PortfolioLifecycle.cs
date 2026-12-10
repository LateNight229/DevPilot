using CommunityToolkit.Mvvm.Input;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Desktop;

internal sealed partial class PortfolioViewModel
{
    [RelayCommand]
    private Task ChangeLifecycleAsync() => RunAsync(async () =>
    {
        if (current is not { } project || Editor?.Transition is not { } option)
        {
            return;
        }

        var review = (project.Lifecycle, option.Target) switch
        {
            (ProjectLifecycle.Archived, ProjectLifecycle.Active) =>
                new ProjectLifecycleReview(OwnerConfirmed: true, EligibilityReviewed: true),
            (ProjectLifecycle.Archived, _) => new(OwnerConfirmed: true),
            (_, ProjectLifecycle.Archived) => new(OwnerConfirmed: true, HasRunningSession: false),
            (ProjectLifecycle.Draft, ProjectLifecycle.Active) =>
                new(OwnerConfirmed: true, GoalsConfirmed: true, HasNextOrPlanningAction: true),
            (ProjectLifecycle.Active, ProjectLifecycle.Paused) =>
                new(HasRunningSession: false, Reason: Editor.Reason.Trim(),
                    NextReviewDate: ProjectEditor.ReadDate(Editor.PauseReviewDate)),
            (ProjectLifecycle.Paused, ProjectLifecycle.Active) => new(ScopeContextAndCapacityReviewed: true),
            (_, ProjectLifecycle.Completed) =>
                new(OwnerConfirmed: true, GoalsConfirmed: true, RequiredMilestonesSatisfied: true),
            (ProjectLifecycle.Completed, ProjectLifecycle.Active) =>
                new(Reason: Editor.Reason.Trim(), AffectedMilestonesReviewed: true),
            _ => throw new PortfolioInputException("Chọn thao tác lifecycle hợp lệ.")
        };

        if (!ProjectLifecycleRules.Allows(project.Lifecycle, project.PreviousLifecycle, option.Target,
            project.Details.NextReviewDate, project.Goals.Any(goal => goal.RetiredAt is null), review))
        {
            throw new PortfolioInputException("Chưa đủ điều kiện. Kiểm tra mục tiêu, ngày review hoặc lý do theo thao tác đã chọn.");
        }

        // Review flags represent facts explicitly attested by the Owner in the confirmation dialog.
        if (confirm(option.Confirmation))
        {
            await WriteAsync(new ChangeProjectLifecycle(option.Target, review), project.Id, project.Revision);
        }
    });
}
