namespace ProjectOS.Domain;

public enum ProjectLifecycle { Draft, Active, Paused, Completed, Archived }

// The local Owner workflow supplies reviewed facts for features introduced in later tasks.
public sealed record ProjectLifecycleReview(
    bool OwnerConfirmed = false,
    bool GoalsConfirmed = false,
    bool HasNextOrPlanningAction = false,
    bool RequiredMilestonesSatisfied = false,
    bool? HasRunningSession = null,
    bool ScopeContextAndCapacityReviewed = false,
    bool EligibilityReviewed = false,
    bool AffectedMilestonesReviewed = false,
    string? Reason = null,
    DateOnly? NextReviewDate = null);

public static class ProjectLifecycleRules
{
    public static bool Allows(ProjectLifecycle current, ProjectLifecycle? previous, ProjectLifecycle target,
        DateOnly? currentReviewDate, bool hasGoal, ProjectLifecycleReview review) =>
        (current, target) switch
        {
            (ProjectLifecycle.Draft, ProjectLifecycle.Active) => review.OwnerConfirmed && review.GoalsConfirmed &&
                hasGoal && review.HasNextOrPlanningAction && (review.NextReviewDate ?? currentReviewDate) is not null,
            (ProjectLifecycle.Active, ProjectLifecycle.Paused) => review.HasRunningSession is false &&
                !string.IsNullOrWhiteSpace(review.Reason) && review.NextReviewDate is not null,
            (ProjectLifecycle.Paused, ProjectLifecycle.Active) => review.ScopeContextAndCapacityReviewed,
            (ProjectLifecycle.Active or ProjectLifecycle.Paused, ProjectLifecycle.Completed) =>
                review.OwnerConfirmed && review.GoalsConfirmed && hasGoal && review.RequiredMilestonesSatisfied,
            (ProjectLifecycle.Draft or ProjectLifecycle.Active or ProjectLifecycle.Paused or ProjectLifecycle.Completed,
                ProjectLifecycle.Archived) => review.OwnerConfirmed && review.HasRunningSession is false,
            (ProjectLifecycle.Archived, _) => previous is not null && previous != ProjectLifecycle.Archived &&
                target == previous && review.OwnerConfirmed &&
                (target != ProjectLifecycle.Active || review.EligibilityReviewed),
            (ProjectLifecycle.Completed, ProjectLifecycle.Active) =>
                !string.IsNullOrWhiteSpace(review.Reason) && review.AffectedMilestonesReviewed,
            _ => false
        };

    public static bool AllowsExecution(ProjectLifecycle lifecycle) => lifecycle == ProjectLifecycle.Active;
}
