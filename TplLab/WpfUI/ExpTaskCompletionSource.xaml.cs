using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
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

namespace WpfUI
{
    /// <summary>
    /// Interaction logic for ExpTaskCompletionSource.xaml
    /// </summary>
    public partial class ExpTaskCompletionSource : UserControl
    {
        private TaskCompletionSource<string>? _tcs1;
        private TaskCompletionSource<string>? _tcs2;
        private TaskCompletionSource<string>? _tcs3;

        private int _btcount1 = 0;
        private int _btcount2 = 0;
        private int _btcount3 = 0;

        public ExpTaskCompletionSource()
        {
            InitializeComponent();
            Init();
        }

        [MemberNotNull(nameof(_tcs1), nameof(_tcs2), nameof(_tcs3))]
        private void Init()
        {
            _tcs1 = new();
            _tcs2 = new();
            _tcs3 = new();

            _btcount1 = 0;
            _btcount2 = 0;
            _btcount3 = 0;

            btOne.Content = $"One {_btcount1}";
            btTwo.Content = $"Two {_btcount2}";
            btThree.Content = $"Three {_btcount3}";

            txtContent.Text = "TaskCompletionSources are ready ...\r\n";
        }

        private void btInit_Click(object sender, RoutedEventArgs e)
        {
            Init();
        }

        private async void btWhenAll_Click(object sender, RoutedEventArgs e)
        {
            if(_tcs1 == null || _tcs2 == null || _tcs3 == null) return;
            var tasks = new[] { _tcs1.Task, _tcs2.Task, _tcs3.Task };

            try
            {
                string[] results = await Task.WhenAll(tasks);
                txtContent.Text = $"Results: {string.Join(", ", results)}";
            }
            catch (Exception ex)
            {
                txtContent.Text = GetVerboseError(ex, tasks);
            }
        }

        private async void btWhenAny_Click(object sender, RoutedEventArgs e)
        {
            if (_tcs1 == null || _tcs2 == null || _tcs3 == null) return;
            var tasks = new[] { _tcs1.Task, _tcs2.Task, _tcs3.Task };

            try
            {
                // await Task.WhenAny does not throw!
                var availableTask = await Task.WhenAny(tasks);

                // This throws an AggregateException (if faulted/canceled)
                var result = availableTask.Result;

                // This throws the original exception (if faulted/canceled)
                //var result = availableTask.GetAwaiter().GetResult();

                txtContent.Text = $"Result: {result}";
            }
            catch (Exception ex)
            {
                txtContent.Text = GetVerboseError(ex, tasks);
            }

        }

        private async void btWhenEach_Click(object sender, RoutedEventArgs e)
        {
            if (_tcs1 == null || _tcs2 == null || _tcs3 == null) return;
            var tasks = new[] { _tcs1.Task, _tcs2.Task, _tcs3.Task };

            try
            {
                await foreach (var task in Task.WhenEach(tasks))
                {
                    txtContent.Text = $"Result: {task.Result}\n";
                }
            }
            catch (Exception ex)
            {
                txtContent.Text = GetVerboseError(ex, tasks);
            }
        }

        private bool SetTaskCompletionSource(Button me, ComboBox cb,
            TaskCompletionSource<string>? tcs, string result, Exception ex)
        {
            bool success = false;
            if (cb.SelectedIndex == 0) success = tcs?.TrySetResult(result) ?? false;
            else if (cb.SelectedIndex == 1) success = tcs?.TrySetException(ex) ?? false;
            else if (cb.SelectedIndex == 2) success = tcs?.TrySetCanceled() ?? false;
            return success;
        }

        private void btOne_Click(object sender, RoutedEventArgs e)
        {
            if (_tcs1 == null) return;

            Exception ex = new InvalidOperationException("Invalid operation (One)");

            string text =$"One {++_btcount1}";
            bool success = SetTaskCompletionSource((Button)sender, cbOne, _tcs1, text, ex);
            text += success ? " ok" : " ko";
            btOne.Content = text;
        }

        private void btTwo_Click(object sender, RoutedEventArgs e)
        {
            if (_tcs2 == null) return;

            Exception ex = new InvalidOperationException("Invalid operation (Two)");

            string text = $"Two {++_btcount2}";
            bool success = SetTaskCompletionSource((Button)sender, cbTwo, _tcs2, text, ex);
            text += success ? " ok" : " ko";
            btTwo.Content = text;
        }

        private void btThree_Click(object sender, RoutedEventArgs e)
        {
            if (_tcs3 == null) return;

            Exception ex = new InvalidOperationException("Invalid operation (Three)");

            string text = $"Three {++_btcount3}";
            bool success = SetTaskCompletionSource((Button)sender, cbThree, _tcs3, text, ex);
            text += success ? " ok" : " ko";
            btThree.Content = text;
        }

        private string GetVerboseError(Exception ex, Task[] tasks)
        {
            StringBuilder sb = new();
            sb.AppendLine($"Exception {ex.GetType().Name}: {ex.Message}");
            if (ex is AggregateException agg)
            {
                foreach(var inner in agg.InnerExceptions)
                {
                    sb.AppendLine($"  Inner {inner.GetType().Name}: {inner.Message}");
                }
            }

            sb.AppendLine("Task inspection:");
            int i = 1;
            foreach (var task in tasks)
            {
                sb.AppendLine($"Task {i++}: {task.Status}");
            }

            return sb.ToString();
        }

    }
}
