using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WpfUI;

/// <summary>
/// Interaction logic for ExpINotifyCompletion.xaml
/// </summary>
public partial class ExpINotifyCompletion : UserControl
{
    private readonly UIAwaiter _uiAwaiter;

    public ExpINotifyCompletion()
    {
        InitializeComponent();
        _uiAwaiter = new UIAwaiter();
    }

    private async void btRun_Click(object sender, RoutedEventArgs e)
    {
        btRun.IsEnabled = false;
        txtContent.Text = string.Empty;

        StringBuilder sb = new();
        sb.AppendLine($"[UI thread] tid: {Thread.CurrentThread.ManagedThreadId}");
        //sb.AppendLine($"[UI thread] UI awaiter IsCompleted: {_uiAwaiter.IsCompleted}");

        try
        {
            await Task.Run(async () =>
            {
                sb.AppendLine($"[Worker thread] tid before delay: {Thread.CurrentThread.ManagedThreadId}");
                //sb.AppendLine($"[Worker thread] awaiter IsCompleted: {_uiAwaiter.IsCompleted}");

                await Task.Delay(500).ConfigureAwait(false);

                sb.AppendLine($"[Worker thread] tid before await: {Thread.CurrentThread.ManagedThreadId}");
                //sb.AppendLine($"[Worker thread] awaiter IsCompleted: {_uiAwaiter.IsCompleted}");

                await _uiAwaiter;

                sb.AppendLine($"[Worker thread] tid after await: {Thread.CurrentThread.ManagedThreadId}");
                txtContent.Text = sb.ToString();
            });
        }
        catch (Exception ex)
        {
            txtContent.Text = $"Error: {ex.Message}";
        }
        finally
        {
            btRun.IsEnabled = true;
        }
    }
}
