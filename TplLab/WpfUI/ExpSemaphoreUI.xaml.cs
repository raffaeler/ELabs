using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WpfUI;

/// <summary>
/// Interaction logic for ExpSemaphoreUI.xaml
/// </summary>
public partial class ExpSemaphoreUI : UserControl
{
    private readonly SemaphoreSlim _uiSemaphore = new(1, 1);
    private int _requestedCount;
    private int _sharedCounter;
    private int _operationId;

    public ExpSemaphoreUI()
    {
        InitializeComponent();
        Reset();
    }

    private async void btNoSemaphore_Click(object sender, RoutedEventArgs e)
    {
        await RunNoLockAsyncOperation();
    }

    private async void btWithSemaphore_Click(object sender, RoutedEventArgs e)
    {
        await RunSemaphoreAsyncOperation();
    }

    private void btReset_Click(object sender, RoutedEventArgs e)
    {
        Reset();
    }

    private async Task RunNoLockAsyncOperation()
    {
        var id = Interlocked.Increment(ref _operationId);
        _requestedCount++;
        UpdateCounters();

        await SimulateClickActionAsync(id, "No lock");
    }

    private async Task RunSemaphoreAsyncOperation()
    {
        var id = Interlocked.Increment(ref _operationId);
        _requestedCount++;
        UpdateCounters();

        txtContent.Text += $"[SEM] #{id} waiting...\r\n";
        await _uiSemaphore.WaitAsync();
        try
        {
            txtContent.Text += $"[SEM] #{id} entering...\r\n";
            await SimulateClickActionAsync(id, "SEM");
        }
        finally
        {
            _uiSemaphore.Release();
        }
    }

    private async Task SimulateClickActionAsync(int id, string mode)
    {
        var snapshot = _sharedCounter;
        txtContent.Text += $"[{mode}] #{id} read={snapshot}\r\n";

        await Task.Delay(1000);

        _sharedCounter = snapshot + 1;
        txtContent.Text += $"[{mode}] #{id} write={_sharedCounter}\r\n";
        UpdateCounters();
    }

    private void Reset()
    {
        _requestedCount = 0;
        _sharedCounter = 0;
        _operationId = 0;

        txtContent.Text = "Logs:\r\n";
        UpdateCounters();
    }

    private void UpdateCounters()
    {
        var lost = _requestedCount - _sharedCounter;
        txtCounters.Text = $"Clicks: {_requestedCount} | Counter: {_sharedCounter} | Lost updates: {lost}";
    }
}
