using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ProjectOS.Application;

internal sealed class SourceCollector(IProjectReader reader, ProjectService projects, IReminderService reminders, Guid workspace, Guid device)
{
    private readonly SemaphoreSlim gate = new(1);
    private const int IntervalSeconds = 30;
    private sealed record Feedback(bool Scanning, DateTimeOffset? At, string? Result, int NewEvents);
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, Feedback> latest = new();

    public object Status(Guid project, bool enabled)
    {
        latest.TryGetValue(project, out var last);
        return new { enabled, intervalSeconds = IntervalSeconds, last };
    }
    private const int Limit = 1024 * 1024;
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes));

    public async Task RunAsync(CancellationToken token)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(IntervalSeconds));
        do
        {
            try { await ScanAsync(null, token); }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                Console.Error.WriteLine("Collector: " + error.GetType().Name);
            }
        } while (await timer.WaitForNextTickAsync(token));
    }

    public async Task ScanAsync(Guid? project, CancellationToken token)
    {
        await gate.WaitAsync(token);
        try
        {
            var sources = await reader.SourcesAsync(workspace, null, token);
            foreach (var group in sources.Where(s => project is null || s.ProjectId == project).GroupBy(s => s.ProjectId))
            {
                var previous = latest.GetValueOrDefault(group.Key) ?? new Feedback(false, null, null, 0);
                latest[group.Key] = previous with { Scanning = true };
                var result = "unchanged";
                var count = 0;
                try
                {
                    foreach (var source in group)
                    {
                        var batch = await ReadAsync(source, token);
                        if ((batch is null ? source.Error : batch.Error) is not null) result = "sourceError";
                        if (batch is null) continue;
                        var current = await projects.ReadAsync(workspace, source.ProjectId, token);
                        if (current is null) continue;
                        var command = Guid.NewGuid();
                        var receipt = await projects.SaveAsync(command, new ProjectWriteRequest(workspace, device, command,
                            source.ProjectId, current.Revision, batch), token);
                        count += receipt.Result.GetProperty("NewEvents").GetInt32();
                        if (result != "sourceError") result = "success";
                        await reminders.ScanAsync(workspace, token);
                    }
                }
                catch
                {
                    result = "error";
                    throw;
                }
                finally
                {
                    latest[group.Key] = new Feedback(false, DateTimeOffset.UtcNow, result, count);
                }
            }
        }
        finally { gate.Release(); }
    }

    private static string Resolve(CollectorSource source)
    {
        var root = Path.GetFullPath(source.Root);
        var path = Path.GetFullPath(source.Path, root);
        var extension = Path.GetExtension(path).ToLowerInvariant();
        if (root.StartsWith(@"\") || !Path.IsPathFullyQualified(root) ||
            !path.StartsWith(Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase) || extension is not (".json" or ".jsonl" or ".md") ||
            source.Path.Split('/').Any(s => s.StartsWith('.') || s.EndsWith(' ') || s.EndsWith('.')))
            throw new InvalidDataException();
        for (var part = path; part is not null; part = Path.GetDirectoryName(part))
        {
            var flags = File.GetAttributes(part);
            if ((flags & (FileAttributes.ReparsePoint | FileAttributes.Device)) != 0)
                throw new InvalidDataException();
        }
        return path;
    }

    private static async Task<CollectSnapshot?> ReadAsync(CollectorSource source, CancellationToken token)
    {
        var parser = Path.GetExtension(source.Path).ToLowerInvariant() + "/1";
        try
        {
            var path = Resolve(source);
            var info = new FileInfo(path);
            var length = info.Length;
            var modified = info.LastWriteTimeUtc.Ticks;
            if (length > Limit) throw new InvalidDataException();
            if (source.Error is null && length == source.Length && modified == source.Modified) return null;

            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
            var bytes = new byte[(int)length];
            await stream.ReadExactlyAsync(bytes, token);
            info.Refresh();
            if (info.Length != length || info.LastWriteTimeUtc.Ticks != modified) throw new IOException();
            var hash = Hash(bytes);
            if (source.Hash == hash && source.Error is null) return null;
            var offset = parser == ".jsonl/1" && source.Prefix is not null && source.Length <= length &&
                Hash(bytes.AsSpan(0, (int)source.Length)) == source.Prefix ? (int)source.Length : 0;
            var text = Utf8.GetString(bytes, offset, bytes.Length - offset).TrimStart('\uFEFF');
            var events = Parse(text, parser, offset);
            var prefix = parser == ".jsonl/1" && text.EndsWith('\n') ? hash : null;
            return new(source.Id, source.Hash, hash, parser, length, modified, prefix, null, events);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or JsonException or InvalidDataException)
        {
            var code = error is JsonException or DecoderFallbackException or InvalidDataException ? "Invalid" : "Unreadable";
            if (source.Error == code) return null;
            return new(source.Id, source.Hash, "error:" + code, parser, 0, 0, null, code, []);
        }
    }

    private static SourceEvent[] Parse(string text, string parser, int offset)
    {
        var events = new List<SourceEvent>();
        if (parser == ".jsonl/1")
        {
            var lineNo = 0;
            foreach (var line in text.Split('\n'))
            {
                lineNo++;
                if (string.IsNullOrWhiteSpace(line)) continue;
                using var json = JsonDocument.Parse(line);
                events.Add(ParseEvent(json.RootElement, $"byte:{offset}/line:{lineNo}", true));
            }
        }
        else
        {
            if (parser == ".md/1")
            {
                var parts = text.Split("```json", StringSplitOptions.None);
                if (parts.Length != 2 || !parts[1].Contains("```")) throw new InvalidDataException();
                text = parts[1].Split("```")[0];
            }
            using var json = JsonDocument.Parse(text);
            var root = json.RootElement;
            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray()) events.Add(ParseEvent(item, $"$[{events.Count}]"));
            }
            else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("tasks", out var tasks))
            {
                var project = RequiredProject(root);
                if (tasks.ValueKind != JsonValueKind.Array) throw new InvalidDataException();
                foreach (var item in tasks.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object) throw new InvalidDataException();
                    var hash = Hash(JsonSerializer.SerializeToUtf8Bytes(item));
                    events.Add(new(hash, hash, $"$.tasks[{events.Count}]", project, Id(item, "id"),
                        Value(item, "code"), null, null, null, null, "Observed"));
                }
            }
            else events.Add(ParseEvent(root, "$"));
        }
        if (events.Count > 1000) throw new InvalidDataException();
        var conflicts = events.GroupBy(e => e.Key).Where(g => g.Select(e => e.Hash).Distinct().Count() > 1)
            .Select(g => g.Key).ToHashSet();
        return events.Select(e => conflicts.Contains(e.Key) ? e with { Error = "Conflict" } : e).ToArray();
    }

    private static string? Value(JsonElement item, string name)
    {
        if (!item.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
        if (value.ValueKind != JsonValueKind.String) throw new InvalidDataException();
        return value.GetString()?.Trim();
    }

    private static Guid? Id(JsonElement item, string name)
    {
        var value = Value(item, name);
        if (value is null) return null;
        return Guid.TryParseExact(value, "D", out var id) && id != Guid.Empty ? id : throw new InvalidDataException();
    }

    private static Guid RequiredProject(JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("schemaVersion", out var version) ||
            version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out var v) || v != 1)
            throw new InvalidDataException();
        return Id(item, "projectId") ?? throw new InvalidDataException();
    }

    private static long? Timestamp(JsonElement item, string name)
    {
        var value = Value(item, name);
        if (value is null) return null;
        if (!value.Contains('T') || !(value.EndsWith('Z') || value.LastIndexOfAny(['+', '-']) > 10) ||
            !DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            throw new InvalidDataException();
        return date.ToUnixTimeMilliseconds();
    }

    private static SourceEvent ParseEvent(JsonElement item, string locator, bool jsonl = false)
    {
        var project = RequiredProject(item);
        var fields = item.EnumerateObject().Select(p => p.Name).ToArray();
        if (fields.Distinct().Count() != fields.Length || fields.Any(f => f is not
            ("schemaVersion" or "projectId" or "taskId" or "code" or "eventId" or "eventAt" or "state" or "executor" or "startedAt" or "ownerConfirmed" or "evidenceRef")))
            throw new InvalidDataException();
        var task = Id(item, "taskId");
        var code = Value(item, "code");
        var state = Value(item, "state");
        if (state is not ("In Progress" or "Review" or "Blocked" or "Unblocked" or "Done" or "Cancelled" or "To Do"))
            throw new InvalidDataException();
        var at = Timestamp(item, "eventAt");
        var started = Timestamp(item, "startedAt");
        var executor = Value(item, "executor") switch { "Codex" => "Codex", "OpenCode" => "OpenCode", null => null, _ => "Other" };
        var eventId = Value(item, "eventId");
        var confirmed = jsonl && state == "Done" && !string.IsNullOrWhiteSpace(eventId) &&
            item.TryGetProperty("ownerConfirmed", out var approval) && approval.ValueKind == JsonValueKind.True;
        var evidence = Value(item, "evidenceRef");
        var hash = Hash(JsonSerializer.SerializeToUtf8Bytes(new { project, task, code, state, at, started, executor }));
        if (confirmed || evidence is not null)
            hash = Hash(JsonSerializer.SerializeToUtf8Bytes(new { hash, confirmed, evidence }));
        var key = string.IsNullOrWhiteSpace(eventId) ? hash : Hash(Utf8.GetBytes(eventId));
        return new(key, hash, locator, project, task, code, state, at, executor, started, null, confirmed, evidence);
    }
}
