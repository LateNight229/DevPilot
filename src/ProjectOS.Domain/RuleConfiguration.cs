namespace ProjectOS.Domain;

public sealed record RuleConfiguration
{
    public const int SchemaVersion = 1;

    public int? WorkdayMinutes { get; init; }
    public int BufferPercent { get; init; } = 15;
    public int? BufferMinutes { get; init; }
    public int MaxActiveSessionsPerDevice { get; init; } = 1;
    public int MaxInProgressTasks { get; init; } = 2;
    public int SessionHeartbeatSeconds { get; init; } = 30;
    public int MaxUnconfirmedTailSeconds { get; init; } = 60;
    public bool PauseOnSleep { get; init; } = true;
    public bool PauseOnLock { get; init; } = true;
    public int MinExecutionBlockMinutes { get; init; } = 15;
    public int MaxExecutionBlockMinutes { get; init; } = 120;
    public int ClarifyTimeboxMinutes { get; init; } = 30;
    public int UnblockTimeboxMinutes { get; init; } = 30;
    public int DailyProjectSwitchTarget { get; init; } = 1;
    public int ReviewIntervalDays { get; init; } = 7;
    public int InactivityReviewDays { get; init; } = 3;
    public int InactivityWarningDays { get; init; } = 7;
    public int CheckpointStaleDays { get; init; } = 7;
    public int DeadlineWarningDays { get; init; } = 3;
    public int ProgressGapWarningPercentPoints { get; init; } = 15;
    public int UrgencyWeight { get; init; } = 30;
    public int DelayWeight { get; init; } = 25;
    public int ValueWeight { get; init; } = 20;
    public int NeglectWeight { get; init; } = 15;
    public int ImpactWeight { get; init; } = 10;
    public int PriorityMinCoveragePercent { get; init; } = 70;
    public int UrgencyHorizonDays { get; init; } = 14;
    public int NeglectSaturationDays { get; init; } = 14;
    public int ImpactSaturationCount { get; init; } = 5;
    public int WeeklyAllocationWindowDays { get; init; } = 7;
    public int AllocationOverageMinutes { get; init; } = 60;
    public int AllocationOveragePercentPoints { get; init; } = 20;
    public int NotificationCooldownHours { get; init; } = 24;
    public TimeOnly? QuietHoursStart { get; init; }
    public TimeOnly? QuietHoursEnd { get; init; }
    public int ForecastHorizonDays { get; init; } = 180;
    public int ThroughputWindowDays { get; init; } = 28;
    public int ThroughputMinDone { get; init; } = 5;
    public int ThroughputMinMinutes { get; init; } = 600;
    public decimal ForecastMultiplierMin { get; init; } = 0.5m;
    public decimal ForecastMultiplierMax { get; init; } = 3m;
    public int WatcherDebounceMilliseconds { get; init; } = 750;
    public int ReconcileMinutes { get; init; } = 10;
    public int BackupDailyKeep { get; init; } = 7;
    public int BackupWeeklyKeep { get; init; } = 4;
    public int TombstoneRetentionDays { get; init; } = 90;

    public bool IsValid() =>
        WorkdayMinutes is null or (>= 0 and <= 1440) &&
        BufferPercent is >= 0 and <= 50 && BufferMinutes is null or (>= 0 and <= 1440) &&
        MaxActiveSessionsPerDevice == 1 && MaxInProgressTasks is >= 1 and <= 20 &&
        SessionHeartbeatSeconds is >= 10 and <= 120 && MaxUnconfirmedTailSeconds >= 0 &&
        MinExecutionBlockMinutes is >= 5 and <= 60 && MaxExecutionBlockMinutes >= MinExecutionBlockMinutes &&
        ClarifyTimeboxMinutes is >= 5 and <= 120 && UnblockTimeboxMinutes is >= 5 and <= 120 &&
        DailyProjectSwitchTarget >= 1 && ReviewIntervalDays >= 1 &&
        InactivityReviewDays >= 1 && InactivityReviewDays < InactivityWarningDays && CheckpointStaleDays >= 1 &&
        DeadlineWarningDays is >= 0 and <= 30 && ProgressGapWarningPercentPoints is >= 0 and <= 100 &&
        UrgencyWeight >= 0 && DelayWeight >= 0 && ValueWeight >= 0 && NeglectWeight >= 0 && ImpactWeight >= 0 &&
        (long)UrgencyWeight + DelayWeight + ValueWeight + NeglectWeight + ImpactWeight == 100 &&
        PriorityMinCoveragePercent is >= 0 and <= 100 && UrgencyHorizonDays > DeadlineWarningDays &&
        NeglectSaturationDays >= InactivityWarningDays && ImpactSaturationCount >= 1 &&
        WeeklyAllocationWindowDays >= 1 && AllocationOverageMinutes >= 0 &&
        AllocationOveragePercentPoints is >= 0 and <= 100 && NotificationCooldownHours >= 1 &&
        (QuietHoursStart is null ? QuietHoursEnd is null : QuietHoursEnd is not null && QuietHoursStart != QuietHoursEnd) &&
        ForecastHorizonDays is >= 7 and <= 730 &&
        ThroughputWindowDays >= 1 && ThroughputMinDone >= 1 && ThroughputMinMinutes >= 1 &&
        ForecastMultiplierMin > 0 && ForecastMultiplierMax >= ForecastMultiplierMin &&
        WatcherDebounceMilliseconds >= 1 && ReconcileMinutes >= 1 &&
        BackupDailyKeep >= 0 && BackupWeeklyKeep >= 0 && TombstoneRetentionDays >= 1;
}
