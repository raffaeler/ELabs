using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WpfUI;

/// <summary>
/// Interaction logic for ExpSyncContext.xaml
/// </summary>
public partial class ExpSyncContext : UserControl
{
    private Thread? _dedicatedThread;
    private Dispatcher? _dedicatedDispatcher;
    private Task<TaskScheduler>? _dedicatedSchedulerTask;

    public ExpSyncContext()
    {
        InitializeComponent();
        txtThread.Text = $"UI thread ID: {Thread.CurrentThread.ManagedThreadId}";
        Unloaded += ExpSyncContext_Unloaded;
    }

    private async void btCurrentSyncContext_Click(object sender, RoutedEventArgs e)
    {
        var uiScheduler = TaskScheduler.FromCurrentSynchronizationContext();

        AppendLine($"[1] Start on UI thread {Thread.CurrentThread.ManagedThreadId}");

        await Task.Run(() =>
        {
            Thread.Sleep(600);
            return $"[1] Background thread {Thread.CurrentThread.ManagedThreadId}";
        })
        .ContinueWith(t =>
        {
            AppendLine(t.Result);
            AppendLine($"[1] Continuation with TaskScheduler.FromCurrentSynchronizationContext on thread {Thread.CurrentThread.ManagedThreadId}");
        }, uiScheduler);
    }

    private async void btCustomSyncContext_Click(object sender, RoutedEventArgs e)
    {
        var uiScheduler = TaskScheduler.FromCurrentSynchronizationContext();
        var customScheduler = await RunCustomScheduler();

        AppendLine($"[2] Start on UI thread {Thread.CurrentThread.ManagedThreadId}");

        await Task.Run(() =>
        {
            Thread.Sleep(600);
            return $"[2] Background thread {Thread.CurrentThread.ManagedThreadId}";
        })
        .ContinueWith(t =>
        {
            var msg = t.Result + Environment.NewLine +
                $"[2] Continuation on the specific thread: {Thread.CurrentThread.ManagedThreadId}";
            return msg;
        }, customScheduler)
        .ContinueWith(t =>
        {
            AppendLine(t.Result);
            AppendLine($"[2] Back to UI thread: {Thread.CurrentThread.ManagedThreadId}");
        }, uiScheduler);
    }

    private void btClear_Click(object sender, RoutedEventArgs e)
    {
        txtContent.Text = string.Empty;
    }

    private Task<TaskScheduler> RunCustomScheduler()
    {
        if (_dedicatedSchedulerTask is not null)
        {
            return _dedicatedSchedulerTask;
        }

        var tcs = new TaskCompletionSource<TaskScheduler>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        _dedicatedThread = new Thread(() =>
        {
            _dedicatedDispatcher = Dispatcher.CurrentDispatcher;
            SynchronizationContext.SetSynchronizationContext(
                new DispatcherSynchronizationContext(_dedicatedDispatcher));

            var scheduler = TaskScheduler.FromCurrentSynchronizationContext();
            tcs.TrySetResult(scheduler);
            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = "ExpSyncContext-DedicatedThread"
        };

        _dedicatedThread.SetApartmentState(ApartmentState.STA);
        _dedicatedThread.Start();

        _dedicatedSchedulerTask = tcs.Task;
        return _dedicatedSchedulerTask;
    }

    private void ExpSyncContext_Unloaded(object sender, RoutedEventArgs e)
    {
        _dedicatedDispatcher?.BeginInvokeShutdown(DispatcherPriority.Background);
    }

    private void AppendLine(string line)
    {
        txtContent.Text += line + Environment.NewLine;
    }
}
