using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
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

namespace WpfUI
{
    /// <summary>
    /// Interaction logic for ExpLoadImages.xaml
    /// </summary>
    public partial class ExpLoadImages : UserControl
    {
        private const string _imageUri = "https://picsum.photos/200";
        private static readonly HttpClient _httpClient = new();

        private CancellationTokenSource? _downloadCts;

        public ExpLoadImages()
        {
            InitializeComponent();
        }

        private async void btLoad20_Click(object sender, RoutedEventArgs e)
        {
            await StartDownloadAsync(20);
        }

        private async void btLoad100_Click(object sender, RoutedEventArgs e)
        {
            await StartDownloadAsync(100);
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            _downloadCts?.Cancel();
        }

        private void btClear_Click(object sender, RoutedEventArgs e)
        {
            icContainer.Items.Clear();
            txtStatus.Text = "Cleared.";
        }

        private async Task StartDownloadAsync(int amount)
        {
            if (_downloadCts != null)
            {
                _downloadCts.Cancel();
                _downloadCts.Dispose();
            }

            var cts = new CancellationTokenSource();
            _downloadCts = cts;

            icContainer.Items.Clear();
            SetBusyState(isBusy: true);
            txtStatus.Text = $"Starting download ({amount} images) ...";

            var downloaded = 0;

            try
            {
                await foreach (var info in LoadImagesAsync(amount, cts.Token))
                {
                    icContainer.Items.Add(info);
                    svImages.ScrollToBottom();
                    downloaded++;
                    txtStatus.Text = $"Downloaded {downloaded}/{amount}";
                }

                txtStatus.Text = $"Completed: {downloaded} images.";
            }
            catch (OperationCanceledException)
            {
                txtStatus.Text = $"Cancelled at {downloaded}/{amount}.";
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Error: {ex.Message}";
            }
            finally
            {
                if (ReferenceEquals(_downloadCts, cts))
                {
                    _downloadCts = null;
                }

                cts.Dispose();
                SetBusyState(isBusy: false);
            }
        }

        private async IAsyncEnumerable<ImageInfo> LoadImagesAsync(
            int amount,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var index in System.Linq.Enumerable.Range(0, amount))
            {
                cancellationToken.ThrowIfCancellationRequested();

                var imageInfo = await GetImageAsync(_imageUri, index, cancellationToken)
                    .ConfigureAwait(false);

                yield return imageInfo;
            }
        }

        private static async Task<ImageInfo> GetImageAsync(
            string uri,
            int index,
            CancellationToken cancellationToken = default)
        {
            var sw = Stopwatch.StartNew();

            using var response = await _httpClient
                .GetAsync(uri, cancellationToken)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            var blob = await response.Content
                .ReadAsByteArrayAsync(cancellationToken)
                .ConfigureAwait(false);

            return new ImageInfo
            {
                Blob = blob,
                Title = $"#{index + 1} - {sw.ElapsedMilliseconds} ms - {blob.Length:N0} bytes"
            };
        }

        private void SetBusyState(bool isBusy)
        {
            btLoad20.IsEnabled = !isBusy;
            btLoad100.IsEnabled = !isBusy;
            btCancel.IsEnabled = isBusy;
        }
    }
}
