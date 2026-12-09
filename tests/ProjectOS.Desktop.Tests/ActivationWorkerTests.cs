using System.IO.Pipes;
using ProjectOS.Infrastructure;
using Xunit;

namespace ProjectOS.Desktop.Tests;

public sealed class ActivationWorkerTests
{
    [Fact]
    public async Task ListenerRejectsInvalidMessagesAndAcknowledgesShow()
    {
        var showCount = 0;
        var name = $"ProjectOS.Test.{Guid.NewGuid():N}";
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var worker = new ActivationWorker(name, _ =>
        {
            Interlocked.Increment(ref showCount);
            return Task.CompletedTask;
        }, () => { });

        await worker.StartAsync(timeout.Token);
        try
        {
            await AssertRejectedAsync(name, [99], timeout.Token);
            await AssertRejectedAsync(name, [1, 99], timeout.Token);
            await AssertRejectedAsync(name, [1, 99, 99], timeout.Token);
            Assert.Equal(0, Volatile.Read(ref showCount));
            Assert.Equal(1, await ExchangeAsync(name, [1], timeout.Token));
            Assert.Equal(1, await ExchangeAsync(name, [1], timeout.Token));
            Assert.Equal(2, Volatile.Read(ref showCount));
        }
        finally
        {
            await worker.StopAsync(timeout.Token);
        }

        Assert.True(worker.ExecuteTask!.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task StopCancelsAnIdleClientAndReleasesPipe()
    {
        var name = $"ProjectOS.Test.{Guid.NewGuid():N}";
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var worker = new ActivationWorker(name, _ => Task.CompletedTask, () => { });
        using var client = OpenClient(name);
        await worker.StartAsync(timeout.Token);
        await client.ConnectAsync(timeout.Token);

        await worker.StopAsync(timeout.Token);
        Assert.True(worker.ExecuteTask!.IsCompletedSuccessfully);
        Assert.Equal(0, await client.ReadAsync(new byte[1], timeout.Token));
    }

    [Fact]
    public async Task ListenerReportsUnexpectedFailure()
    {
        var name = $"ProjectOS.Test.{Guid.NewGuid():N}";
        using var occupied = new NamedPipeServerStream(name, PipeDirection.InOut, 1,
            PipeTransmissionMode.Message, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var reported = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var worker = new ActivationWorker(name, _ => Task.CompletedTask, () => reported.TrySetResult());
        await worker.StartAsync(timeout.Token);

        await reported.Task.WaitAsync(timeout.Token);
        await Assert.ThrowsAnyAsync<IOException>(() => worker.ExecuteTask!.WaitAsync(timeout.Token));
    }

    private static NamedPipeClientStream OpenClient(string name) =>
        new(".", name, PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);

    private static async Task AssertRejectedAsync(string name, byte[] request, CancellationToken token)
    {
        try
        {
            Assert.Equal(0, await ExchangeAsync(name, request, token));
        }
        catch (IOException)
        {
            // Windows can report the server-side disconnect as a broken pipe.
        }
    }

    private static async Task<int> ExchangeAsync(string name, byte[] request, CancellationToken token)
    {
        using var client = OpenClient(name);
        await client.ConnectAsync(token);
        await client.WriteAsync(request, token);
        var reply = new byte[1];
        return await client.ReadAsync(reply, token) == 0 ? 0 : reply[0];
    }
}
