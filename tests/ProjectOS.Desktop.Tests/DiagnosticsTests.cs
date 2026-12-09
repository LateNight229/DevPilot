using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ProjectOS.Infrastructure;
using Xunit;

namespace ProjectOS.Desktop.Tests;

public sealed class DiagnosticsTests
{
    [Fact]
    public async Task DpapiFixtureRoundTripsAndIsAbsentFromDiagnosticLogAndExport()
    {
        const string sentinel = "T006-synthetic-canary-not-a-credential";
        var directory = Path.Combine(Path.GetTempPath(), "ProjectOS.T006", Guid.NewGuid().ToString("N"));
        try
        {
            var protector = new WindowsSecretProtector();
            var protectedSecret = protector.Protect(Encoding.UTF8.GetBytes(sentinel));
            Assert.DoesNotContain(sentinel, Encoding.UTF8.GetString(protectedSecret), StringComparison.Ordinal);
            var restored = new WindowsSecretProtector().Unprotect(protectedSecret);
            try
            {
                Assert.Equal(sentinel, Encoding.UTF8.GetString(restored));
            }
            finally
            {
                CryptographicOperations.ZeroMemory(restored);
            }

            // Simulate a failure with sensitive exception text. The diagnostic contract accepts its outcome only.
            var failure = new InvalidOperationException(sentinel);
            Assert.Contains(sentinel, failure.Message, StringComparison.Ordinal);
            var entry = new DiagnosticEvent(new DateTimeOffset(2026, 12, 7, 9, 0, 0, TimeSpan.FromHours(7)),
                DiagnosticOperation.StartHost, DiagnosticOutcome.Failed, Guid.NewGuid(), 12);
            var diagnostics = new LocalDiagnostics(directory);
            await diagnostics.AppendAsync(entry);
            var export = LocalDiagnostics.PreviewExport(entry);
            var exportPath = Path.Combine(directory, "diagnostics-export.json");
            await File.WriteAllTextAsync(exportPath, export);
            var log = await File.ReadAllTextAsync(Directory.GetFiles(directory, "*.jsonl").Single());
            Assert.DoesNotContain(sentinel, log, StringComparison.Ordinal);
            Assert.DoesNotContain(sentinel, await File.ReadAllTextAsync(exportPath), StringComparison.Ordinal);
            using var payload = JsonDocument.Parse(log);
            Assert.Equal("Failed", payload.RootElement.GetProperty("outcome").GetString());
            Assert.Equal(TimeSpan.Zero, payload.RootElement.GetProperty("utc").GetDateTimeOffset().Offset);
            Assert.Equal(entry.CorrelationId, payload.RootElement.GetProperty("correlationId").GetGuid());
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
