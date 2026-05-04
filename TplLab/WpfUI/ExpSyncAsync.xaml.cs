using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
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
/// Interaction logic for ExpSyncAsync.xaml
/// </summary>
public partial class ExpSyncAsync : UserControl
{
    private string _filename = "DeBelloGallico_LiberI.txt";
    private int _syncCounter = 0;
    private int _asyncCounter = 0;

    public ExpSyncAsync()
    {
        InitializeComponent();
        txtThread.Text = $"Thread ID: {Thread.CurrentThread.ManagedThreadId}";
    }

    private void btSync_Click(object sender, RoutedEventArgs e)
    {
        txtContent.Text = $"Loading... Counter={++_syncCounter}";
        Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Render);

        Thread.Sleep(2000);
        var content = File.ReadAllText(_filename);

        txtContent.Text = content;
    }

    private async void btAsync_Click(object sender, RoutedEventArgs e)
    {
        txtContent.Text = $"Loading... Counter={++_asyncCounter}";

        await Task.Delay(2000);
        var content = await File.ReadAllTextAsync(_filename);

        //var task = Task.Delay(2000)
        //    .ContinueWith(async _ => await File.ReadAllTextAsync(_filename))
        //    .ContinueWith;

        txtContent.Text = content;
    }

    private async void btExperiment_Click(object sender, RoutedEventArgs e)
    {
        StringBuilder sb = new();
        sb.AppendLine($"[1] Thread ID: {Thread.CurrentThread.ManagedThreadId}");
        await Task.Delay(10);
        sb.AppendLine($"[2] Thread ID: {Thread.CurrentThread.ManagedThreadId}");
        await Task.Delay(10).ConfigureAwait(false);
        sb.AppendLine($"[3] Thread ID: {Thread.CurrentThread.ManagedThreadId}");
        await Task.Delay(10);
        sb.AppendLine($"[4] Thread ID: {Thread.CurrentThread.ManagedThreadId}");

        Dispatcher.Invoke(() => txtContent.Text = sb.ToString());
    }

}
