using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

namespace ProjectOS.Infrastructure;

[SupportedOSPlatform("windows")]
public sealed class SingleInstance : IDisposable
{
    internal const byte Show = 1;
    private readonly Mutex mutex;

    public SingleInstance()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var name = $"ProjectOS.v1.{identity.User!.Value}";
        PipeName = $"{name}.Activation";
        mutex = new Mutex(false, $@"Global\{name}");
        try
        {
            IsPrimary = mutex.WaitOne(0);
        }
        catch (AbandonedMutexException)
        {
            IsPrimary = true;
        }
    }

    public bool IsPrimary { get; }
    public string PipeName { get; }

    public async Task ForwardShowAsync(CancellationToken cancellationToken)
    {
        using var pipe = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut,
            PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly, TokenImpersonationLevel.Identification);
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        await pipe.ConnectAsync(deadline.Token).ConfigureAwait(false);
        if (GetNamedPipeServerProcessId(pipe.SafePipeHandle, out var processId))
        {
            AllowSetForegroundWindow(processId);
        }

        await pipe.WriteAsync(new byte[] { Show }, deadline.Token).ConfigureAwait(false);
        var reply = new byte[1];
        if (await pipe.ReadAsync(reply, deadline.Token).ConfigureAwait(false) != 1 || reply[0] != Show)
        {
            throw new IOException("The existing instance did not acknowledge activation.");
        }
    }

    // Mutex ownership belongs to the thread that constructed this instance.
    public void Dispose()
    {
        if (IsPrimary)
        {
            mutex.ReleaseMutex();
        }

        mutex.Dispose();
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetNamedPipeServerProcessId(SafePipeHandle pipe, out uint processId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool AllowSetForegroundWindow(uint processId);
}
