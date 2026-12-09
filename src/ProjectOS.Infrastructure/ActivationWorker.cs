using System.IO.Pipes;
using System.Runtime.Versioning;
using Microsoft.Extensions.Hosting;

namespace ProjectOS.Infrastructure;

[SupportedOSPlatform("windows")]
public sealed class ActivationWorker(string pipeName, Func<CancellationToken, Task> show, Action reportUnavailable)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var pipe = new NamedPipeServerStream(pipeName, PipeDirection.InOut, 1,
                PipeTransmissionMode.Message, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);

            while (!stoppingToken.IsCancellationRequested)
            {
                await pipe.WaitForConnectionAsync(stoppingToken).ConfigureAwait(false);
                try
                {
                    await HandleClientAsync(pipe, stoppingToken).ConfigureAwait(false);
                }
                finally
                {
                    pipe.Disconnect();
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        catch
        {
            reportUnavailable();
            throw;
        }
    }

    private async Task HandleClientAsync(NamedPipeServerStream pipe, CancellationToken stoppingToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(2));
        var request = new byte[2];
        try
        {
            if (await pipe.ReadAsync(request, deadline.Token).ConfigureAwait(false) == 1
                && pipe.IsMessageComplete && request[0] == SingleInstance.Show)
            {
                await show(deadline.Token).ConfigureAwait(false);
                await pipe.WriteAsync(request.AsMemory(0, 1), deadline.Token).ConfigureAwait(false);
                // Wait for the client to read the acknowledgement and close before disconnecting.
                await pipe.ReadAsync(request, deadline.Token).ConfigureAwait(false);
            }
        }
        catch (IOException)
        {
            // A disconnected client must not stop the listener.
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
        }
    }
}
