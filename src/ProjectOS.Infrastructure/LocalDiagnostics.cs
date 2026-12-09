using System.Text.Json;

namespace ProjectOS.Infrastructure;

public enum DiagnosticOperation { StartHost, ActivateShell, SaveSettings }
public enum DiagnosticOutcome { Succeeded, Failed }

public sealed record DiagnosticEvent(DateTimeOffset OccurredAt, DiagnosticOperation Operation,
    DiagnosticOutcome Outcome, Guid CorrelationId, long DurationMilliseconds);

public sealed class LocalDiagnostics(string directory)
{
    private const int FileLimit = 5;
    private const long RotationBytes = 10 * 1024 * 1024;
    private readonly SemaphoreSlim writeLock = new(1);

    // The same allowlist produces the export preview and the local log. Callers cannot supply
    // messages, exceptions, paths, credential data, or arbitrary names.
    public static string PreviewExport(DiagnosticEvent entry) => JsonSerializer.Serialize(new
    {
        schemaVersion = 1,
        utc = entry.OccurredAt.ToUniversalTime(),
        level = entry.Outcome == DiagnosticOutcome.Succeeded ? "Information" : "Error",
        component = entry.Operation == DiagnosticOperation.SaveSettings ? "Settings" : "Desktop",
        operation = Enum.IsDefined(entry.Operation) ? entry.Operation.ToString() : "Unknown",
        outcome = Enum.IsDefined(entry.Outcome) ? entry.Outcome.ToString() : "Unknown",
        correlationId = entry.CorrelationId,
        durationMilliseconds = Math.Max(0, entry.DurationMilliseconds)
    });

    public async Task AppendAsync(DiagnosticEvent entry, CancellationToken cancellationToken = default)
    {
        var line = PreviewExport(entry);
        await writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            Directory.CreateDirectory(directory);
            var active = LogPath(0);
            if (File.Exists(active) && new FileInfo(active).Length >= RotationBytes)
            {
                for (var index = FileLimit - 2; index >= 0; index--)
                {
                    var previous = LogPath(index);
                    if (File.Exists(previous))
                    {
                        File.Move(previous, LogPath(index + 1), overwrite: true);
                    }
                }
            }

            await File.AppendAllTextAsync(active, line + Environment.NewLine, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            writeLock.Release();
        }
    }

    private string LogPath(int index) => Path.Combine(directory, $"diagnostics-{index}.jsonl");
}
