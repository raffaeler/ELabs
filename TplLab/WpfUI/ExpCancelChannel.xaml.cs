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
/// Interaction logic for ExpCancelChannel.xaml
/// </summary>
public partial class ExpCancelChannel : UserControl
{
    private Thread? _thread;
    private CancellationTokenSource? _cts;
    private Channel<int>? _channel;

    private sealed record WorkerState(
        ChannelWriter<int> Writer,
        CancellationToken Token,
        TaskCompletionSource<int> Tcs);

    public ExpCancelChannel()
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

        var cts = new CancellationTokenSource();
        var channel = Channel.CreateUnbounded<int>();
        var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(Worker)
        {
            Priority = ThreadPriority.BelowNormal,
            IsBackground = true,
        };

        _cts = cts;
        _channel = channel;
        _thread = thread;

        thread.Start(new WorkerState(channel.Writer, cts.Token, tcs));

        txtContent.Text = "Started!\r\n";

        try
        {
            await foreach (var data in channel.Reader.ReadAllAsync(cts.Token))
            {
                txtContent.Text += $"Updating ({data}) ...\r\n";
                pbar.Value = data;
            }
        }
        catch (OperationCanceledException)
        {
        }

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
            _channel = null;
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
        var writer = state.Writer;
        var token = state.Token;
        var tcs = state.Tcs;

        int value = 0;
        writer.TryWrite(value);

        while (value < 100)
        {
            if (token.WaitHandle.WaitOne(500))
            {
                break;
            }

            value += 5;
            writer.TryWrite(value);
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

        writer.TryComplete();

        Dispatcher.BeginInvoke(() => txtContent.Text += $"""
                    Worker thread ended at {value}%

                    """);
    }

}
