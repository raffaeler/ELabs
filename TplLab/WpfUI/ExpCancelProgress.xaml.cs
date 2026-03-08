using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfUI;

/// <summary>
/// Interaction logic for ExpCancelProgress.xaml
/// </summary>
public partial class ExpCancelProgress : UserControl
{
    private Thread? _thread;
    private CancellationTokenSource? _cts;

    private sealed record WorkerState(
        IProgress<int> Progress,
        CancellationToken Token,
        TaskCompletionSource<int> Tcs);

    public ExpCancelProgress()
    {
        InitializeComponent();
    }

    private async void btStart_Click(object sender, RoutedEventArgs e)
    {
        var previousThread = _thread;
        var previousCts = _cts;

        if (previousCts != null)
        {
            previousCts.Cancel();

            if (previousThread != null)
            {
                previousThread.Join();
            }

            previousCts.Dispose();
        }

        Progress<int> progress = new Progress<int>(data =>
        {
            txtContent.Text += $"Updating ({data}) ...\r\n";
            pbar.Value = data;
        });

        var cts = new CancellationTokenSource();
        var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(Worker)
        {
            Priority = ThreadPriority.BelowNormal,
            IsBackground = true,
        };

        _cts = cts;
        _thread = thread;

        thread.Start(new WorkerState(progress, cts.Token, tcs));

        txtContent.Text = "Started!\r\n";

        try
        {
            var result = await tcs.Task;
            txtContent.Text += $"Completed with result: {result}\r\n";
        }
        catch (OperationCanceledException)
        {
            txtContent.Text += "Task cancelled.\r\n";
        }
        catch (Exception ex)
        {
            txtContent.Text += $"Task failed with exception: {ex.Message}\r\n";
        }

        thread.Join();

        if (ReferenceEquals(_cts, cts))
        {
            _cts.Dispose();
            _cts = null;
            _thread = null;
        }
    }

    private void btCancel_Click(object sender, RoutedEventArgs e)
    {
        txtContent.Text += "Cancelling ...\r\n";

        _cts?.Cancel();
    }

    private void Worker(object? param)
    {
        var state = (WorkerState)param!;
        var progress = state.Progress;
        var token = state.Token;
        var tcs = state.Tcs;

        int value = 0;

        while (value < 100)
        {
            if (token.WaitHandle.WaitOne(500))
            {
                break;
            }

            value += 5;
            progress.Report(value);
        }

        if (token.IsCancellationRequested)
        {
            Dispatcher.BeginInvoke(() => txtContent.Text += $"""
                Canceled at {value}%

                """);
            tcs.TrySetCanceled(token);
        }
        else
        {
            tcs.TrySetResult(value);
        }

        Dispatcher.BeginInvoke(() => txtContent.Text += $"""
                    Worker thread ended at {value}%

                    """);
    }
}
