using System.Text;

namespace TorrentFree.Services;

/// <summary>Local, bounded diagnostics. Breadcrumbs contain event/state names, never activation payloads.</summary>
internal sealed class DiagnosticLog(string path, string environment)
{
    private readonly BoundedCrashLog _file = new(path);
    private readonly Queue<string> _events = new();
    private readonly object _gate = new();
    private readonly string _session = Guid.NewGuid().ToString("N");

    public void Breadcrumb(string state)
    {
        lock (_gate)
        {
            if (_events.Count == 32) _events.Dequeue();
            _events.Enqueue($"{DateTimeOffset.UtcNow:O} thread={Environment.CurrentManagedThreadId} {state}");
        }
    }

    public static bool IsSupportLine(string line) =>
        line.Length <= 160 && System.Text.RegularExpressions.Regex.IsMatch(line,
            @"\A(?:HRESULT=0x[0-9A-F]{8}|\[[0-9T:Z.+-]+\] (?:Windows\.(?:UIResponsive|UIUnresponsive)|WinUI\.UnhandledException|AppDomain\.UnhandledException|TaskScheduler\.UnobservedTaskException) session=[0-9a-f]{32} thread=[0-9]+|[0-9T:Z.+-]+ thread=[0-9]+ (?:Import\.(?:File|Magnet)|Queue\.Remove|Selection\.Open|Session\.Start))\z");

    public void Write(string source, Exception? exception = null, string? details = null)
    {
        try
        {
            var entry = new StringBuilder()
                .AppendLine($"[{DateTimeOffset.UtcNow:O}] {source} session={_session} thread={Environment.CurrentManagedThreadId}")
                .AppendLine(environment);
            lock (_gate)
                foreach (var state in _events) entry.AppendLine(state);
            if (exception is not null)
                entry.AppendLine($"HRESULT=0x{exception.HResult:X8}").AppendLine(exception.ToString());
            if (!string.IsNullOrWhiteSpace(details)) entry.AppendLine(details);
            entry.AppendLine("---");
            _file.Append(entry.ToString());
        }
        catch { /* Diagnostics must not replace the original exception or prevent shutdown. */ }
    }
}
