namespace ProjectOS.Application;

public sealed record ConfigureSource(string Path, bool Enabled, bool Trusted) : ProjectChange;
public sealed record CollectorSource(Guid Id, Guid ProjectId, long Revision, string Root, string Path,
    bool Enabled, bool Trusted, string? Hash, string? Error, long? ReadAt, long Length, long Modified, string? Prefix);
public sealed record Observation(string Locator, string Result, string? State, Guid? TaskId, long? EventAt,
    long ReadAt, string Hash, string Parser, string? Executor, long? StartedAt);
public sealed record SourceEvent(string Key, string Hash, string Locator, Guid? ProjectId, Guid? TaskId,
    string? Code, string? State, long? At, string? Executor, long? StartedAt, string? Error,
    bool OwnerConfirmed = false, string? EvidenceRef = null);
public sealed record CollectSnapshot(Guid SourceId, string? PreviousHash, string Hash, string Parser,
    long Length, long Modified, string? Prefix, string? Error, SourceEvent[] Events) : ProjectChange;


public sealed record WorkEvidence(Guid TaskId, long? EventAt, long ReadAt, string? Executor,
    long? StartedAt, string? State, string Result, bool Available);
