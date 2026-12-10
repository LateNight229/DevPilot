namespace ProjectOS.Application;

public enum ProjectPlanningField { Goal, Deadline, Milestone, Estimate, NextAction }

public sealed record ProjectPlanning(IReadOnlyList<ProjectPlanningField> MissingFields, ProjectPlanningField FieldToClarify)
{
    public static ProjectPlanning From(ProjectSnapshot project)
    {
        var missing = new List<ProjectPlanningField>();
        if (!project.Goals.Any(goal => goal.RetiredAt is null))
        {
            missing.Add(ProjectPlanningField.Goal);
        }
        // The current schema has no deadline, milestone, estimate or next-action records.
        missing.AddRange([ProjectPlanningField.Deadline, ProjectPlanningField.Milestone,
            ProjectPlanningField.Estimate, ProjectPlanningField.NextAction]);
        return new(missing.AsReadOnly(), missing[0]);
    }
}
