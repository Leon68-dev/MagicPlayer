using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace RetroPlayer.Base.Services;

/// <summary>
/// Windows implementation of IScreenSaverInhibitor using SetThreadExecutionState on the owning Dispatcher thread.
/// </summary>
public sealed class WindowsScreenSaverInhibitor : IScreenSaverInhibitor
{
    [Flags]
    private enum ExecutionState : uint
    {
        EsSystemRequired = 0x00000001,
        EsDisplayRequired = 0x00000002,
        EsContinuous = 0x80000000
    }

    private readonly Dispatcher _dispatcher;
    private bool _isPreventing;
    private bool _isDisposed;

    public WindowsScreenSaverInhibitor()
    {
        _dispatcher = Dispatcher.CurrentDispatcher;
    }

    /// <summary>
    /// Enables or clears the OS display-on and system-awake state when transition occurs.
    /// </summary>
    public void SetPreventScreenSaver(bool prevent)
    {
        if (_isDisposed)
        {
            return;
        }

        if (_dispatcher.CheckAccess())
        {
            ApplyStateOnDispatcherThread(prevent);
            return;
        }

        if (!_dispatcher.HasShutdownStarted && !_dispatcher.HasShutdownFinished)
        {
            _dispatcher.BeginInvoke(() => ApplyStateOnDispatcherThread(prevent));
        }
    }

    /// <summary>
    /// Restores standard Windows screensaver and sleep behavior when disposed.
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        if (_dispatcher.CheckAccess())
        {
            ApplyStateOnDispatcherThread(false);
        }
        else if (!_dispatcher.HasShutdownStarted && !_dispatcher.HasShutdownFinished)
        {
            _dispatcher.Invoke(() => ApplyStateOnDispatcherThread(false));
        }
    }

    private void ApplyStateOnDispatcherThread(bool prevent)
    {
        if (_isPreventing == prevent)
        {
            return;
        }

        _isPreventing = prevent;
        ExecutionState flags = prevent
            ? (ExecutionState.EsContinuous | ExecutionState.EsDisplayRequired | ExecutionState.EsSystemRequired)
            : ExecutionState.EsContinuous;

        _ = SetThreadExecutionState(flags);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern ExecutionState SetThreadExecutionState(ExecutionState esFlags);
}