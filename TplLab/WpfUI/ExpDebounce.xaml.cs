using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WpfUI;

/// <summary>
/// Interaction logic for ExpDebounce.xaml
/// </summary>
public partial class ExpDebounce : UserControl
{
    private const string _filename = "DeBelloGallico_LiberI.txt";

    private static readonly string[] _catalog = LoadCatalogFromFile();

    private readonly TimeSpan _debounceDelay = TimeSpan.FromMilliseconds(450);

    private CancellationTokenSource? _debounceCts;
    private CancellationTokenSource? _requestCts;
    private int _requestId;

    public ExpDebounce()
    {
        InitializeComponent();
        txtStatus.Text = "Type to start a live search (debounce + cancellation).";
        txtContent.Text = "Results:\r\n";

        Unloaded += (_, _) => DisposeTokens();
    }

    private void btClear_Click(object sender, RoutedEventArgs e)
    {
        txtQuery.Text = string.Empty;
        txtStatus.Text = "Input cleared.";
        txtContent.Text = "Results:\r\n";
    }

    private void txtQuery_TextChanged(object sender, TextChangedEventArgs e)
    {
        var query = txtQuery.Text.Trim();
        StartDebouncedSearch(query);
    }

    private void StartDebouncedSearch(string query)
    {
        _debounceCts?.Cancel();
        _debounceCts?.Dispose();

        var debounceCts = new CancellationTokenSource();
        _debounceCts = debounceCts;

        _ = DebounceThenSearchAsync(query, debounceCts.Token);
    }

    private async Task DebounceThenSearchAsync(string query, CancellationToken debounceToken)
    {
        try
        {
            txtStatus.Text = "Typing...";
            await Task.Delay(_debounceDelay, debounceToken);

            await ExecuteSearchAsync(query, debounceToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task ExecuteSearchAsync(string query, CancellationToken debounceToken)
    {
        _requestCts?.Cancel();
        _requestCts?.Dispose();

        var requestCts = CancellationTokenSource.CreateLinkedTokenSource(debounceToken);
        _requestCts = requestCts;

        var requestToken = requestCts.Token;
        var id = Interlocked.Increment(ref _requestId);

        if (string.IsNullOrWhiteSpace(query))
        {
            txtStatus.Text = "Type something to search.";
            txtContent.Text = "Results:\r\n";
            return;
        }

        txtStatus.Text = $"Searching '{query}'... request #{id}";

        try
        {
            var results = await SimulateRemoteSearchAsync(query, requestToken);
            if (!ReferenceEquals(_requestCts, requestCts))
            {
                return;
            }

            txtStatus.Text = $"Completed request #{id}: {results.Length} result(s).";
            txtContent.Text = $"Results for '{query}':\r\n" +
                string.Join("\r\n", results.Select(x => $" - {x}"));
        }
        catch (OperationCanceledException)
        {
            if (ReferenceEquals(_requestCts, requestCts))
            {
                txtStatus.Text = $"Request #{id} canceled.";
            }
        }
    }

    private static async Task<string[]> SimulateRemoteSearchAsync(string query, CancellationToken token)
    {
        await Task.Delay(900 + (query.Length * 80), token);

        return _catalog
            .Where(x => x.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(8)
            .ToArray();
    }

    private static string[] LoadCatalogFromFile()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, _filename);
        if (!File.Exists(filePath))
        {
            return [];
        }

        var content = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(content))
        {
            return [];
        }

        var matches = Regex.Matches(content, @"[^.!?\r\n]+[.!?]?");

        return matches
            .Select(m => m.Value.Trim())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToArray();
    }

    private void DisposeTokens()
    {
        _debounceCts?.Cancel();
        _debounceCts?.Dispose();
        _debounceCts = null;

        _requestCts?.Cancel();
        _requestCts?.Dispose();
        _requestCts = null;
    }
}
