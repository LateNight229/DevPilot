using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;

namespace ProjectOS.Desktop;

public partial class PortfolioWindow : Window
{
    public PortfolioWindow() => InitializeComponent();

    internal bool Confirm(string message) =>
        System.Windows.MessageBox.Show(this, message, "Xác nhận thao tác", MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

    private async void OnLoaded(object sender, RoutedEventArgs args)
    {
        Loaded -= OnLoaded;
        if (DataContext is PortfolioViewModel portfolio)
        {
            await portfolio.RefreshCommand.ExecuteAsync(null);
        }
    }

    private void OnStatusUpdated(object sender, DataTransferEventArgs args)
    {
        if (sender is TextBlock text)
        {
            UIElementAutomationPeer.CreatePeerForElement(text)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }

    private void OnNewGoal(object sender, RoutedEventArgs args)
    {
        if (((FrameworkElement)sender).DataContext is ProjectEditor { Editable: true } editor)
        {
            editor.SelectedGoal = null;
            editor.GoalTitle = "";
            editor.GoalDescription = "";
            editor.GoalRequired = true;
            GoalTitle.Focus();
        }
    }

    private void OnClosing(object? sender, CancelEventArgs args) =>
        args.Cancel = DataContext is PortfolioViewModel { Busy: true };
}
