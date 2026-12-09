using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProjectOS.Infrastructure;
using System.Windows;
using Forms = System.Windows.Forms;

namespace ProjectOS.Desktop;

public partial class App : System.Windows.Application
{
    private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(5);
    private SingleInstance? instance;
    private IHost? host;
    private MainWindow? shell;
    private Forms.NotifyIcon? tray;
    private ThemeResources? theme;
    private bool stopping;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        if (e.Args is not ([] or ["Show"]))
        {
            Shutdown(2);
            return;
        }

        try
        {
            instance = new SingleInstance();
            if (!instance.IsPrimary)
            {
                await instance.ForwardShowAsync(CancellationToken.None);
                Shutdown();
                return;
            }

            theme = new ThemeResources(Resources);
            shell = new MainWindow();
            var viewModel = new ShellViewModel(new WindowsStartup(Environment.ProcessPath!),
                shell.RegisterHotkey, theme.SetDark);
            shell.DataContext = viewModel;
            shell.HotkeyActivated += ToggleShell;
            MainWindow = shell;
            shell.Closing += (_, args) =>
            {
                if (!stopping)
                {
                    args.Cancel = true;
                    shell.Hide();
                }
            };

            var builder = Host.CreateEmptyApplicationBuilder(settings: null);
            builder.Services.Configure<HostOptions>(options =>
            {
                options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
                options.ShutdownTimeout = ShutdownTimeout;
            });
            builder.Services.AddHostedService(_ => new ActivationWorker(instance.PipeName,
                token => Dispatcher.InvokeAsync(ShowShell, cancellationToken: token,
                    priority: System.Windows.Threading.DispatcherPriority.Normal).Task,
                () => Dispatcher.BeginInvoke(() => viewModel.ReportActivationUnavailable())));
            host = builder.Build();

            await host.StartAsync();
            if (!stopping)
            {
                CreateTray();
                viewModel.ApplyHotkey();
                ShowShell();
            }
        }
        catch (Exception)
        {
            if (!stopping)
            {
                System.Windows.MessageBox.Show(instance is { IsPrimary: false }
                    ? "Không thể mở cửa sổ của phiên Project OS đang chạy."
                    : "Không thể khởi động Project OS.", "Project OS", MessageBoxButton.OK, MessageBoxImage.Error);
                await StopAndShutdownAsync(1);
            }
        }
    }

    private void CreateTray()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Mở Project OS", null, (_, _) => ShowShell());
        menu.Items.Add("Thoát", null, async (_, _) => await StopAndShutdownAsync());
        tray = new Forms.NotifyIcon
        {
            Text = "Project OS",
            Icon = System.Drawing.SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true
        };
        tray.DoubleClick += (_, _) => ShowShell();
    }

    private void ShowShell()
    {
        if (stopping || shell is null)
        {
            return;
        }

        shell.Show();
        if (shell.WindowState == WindowState.Minimized)
        {
            shell.WindowState = WindowState.Normal;
        }

        shell.Activate();
    }

    private void ToggleShell()
    {
        if (shell is { IsVisible: true, IsActive: true, WindowState: not WindowState.Minimized })
        {
            shell.Hide();
        }
        else
        {
            ShowShell();
        }
    }

    private async Task StopAndShutdownAsync(int exitCode = 0)
    {
        if (stopping)
        {
            return;
        }

        stopping = true;
        shell?.ReleaseHotkey();
        DisposeTray();
        try
        {
            if (host is not null)
            {
                using var deadline = new CancellationTokenSource(ShutdownTimeout);
                await Task.Run(() => host.StopAsync(deadline.Token)).WaitAsync(deadline.Token);
            }
        }
        catch (Exception)
        {
            exitCode = 1;
        }
        finally
        {
            Shutdown(exitCode);
        }
    }

    protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
    {
        stopping = true;
        shell?.ReleaseHotkey();
        host?.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication();
        base.OnSessionEnding(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        DisposeTray();
        try
        {
            theme?.Dispose();
            host?.Dispose();
        }
        finally
        {
            instance?.Dispose();
            base.OnExit(e);
        }
    }

    private void DisposeTray()
    {
        if (tray is not null)
        {
            tray.Visible = false;
            tray.ContextMenuStrip?.Dispose();
            tray.Dispose();
            tray = null;
        }
    }
}
