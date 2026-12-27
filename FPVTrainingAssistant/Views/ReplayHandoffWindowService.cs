using System.Windows;
using FPVTrainingAssistant.Models;
using FPVTrainingAssistant.Services;
using FPVTrainingAssistant.ViewModels;

namespace FPVTrainingAssistant.Views;

public sealed class ReplayHandoffWindowService : IReplayHandoffWindowService
{
    private ReplayHandoffWindow? _window;
    private TrainingSession? _session;

    public void Show(ReplayLaunchRequest request)
    {
        if (_window is not null && ReferenceEquals(_session, request.Session))
        {
            if (_window.WindowState == WindowState.Minimized) _window.WindowState = WindowState.Normal;
            _window.Activate();
            return;
        }

        _window?.Close();
        var window = new ReplayHandoffWindow(new ReplayHandoffViewModel(request.Session)) { Owner = Application.Current.MainWindow };
        window.Closed += (_, _) =>
        {
            if (!ReferenceEquals(_window, window)) return;
            _window = null;
            _session = null;
        };
        _window = window;
        _session = request.Session;
        try { window.Show(); }
        catch { window.Close(); _window = null; _session = null; throw; }
    }
}
