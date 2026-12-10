namespace ProjectOS.Domain;

public enum PlanRevisionKind { Baseline, Current }
public enum PlanWeightMode { EffortMinutes, Points }
public enum BaselineMappingMode { Unchanged, ReplacementAll, Removed, Unknown }

public static class BaselineDelivery
{
    public static bool? IsEarned(BaselineMappingMode mode, bool originalAccepted,
        IReadOnlyList<bool> replacementsAccepted) => mode switch
    {
        BaselineMappingMode.Unchanged or BaselineMappingMode.Removed => originalAccepted,
        BaselineMappingMode.ReplacementAll => replacementsAccepted.Count > 0 && replacementsAccepted.All(accepted => accepted),
        _ => null
    };
}
