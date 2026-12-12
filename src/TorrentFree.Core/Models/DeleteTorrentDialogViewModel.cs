using CommunityToolkit.Mvvm.ComponentModel;
using TorrentFree.Services;

namespace TorrentFree.Models;

public partial class DeleteTorrentDialogViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string TorrentName { get; set; }

    [ObservableProperty]
    public partial bool DeleteTorrentFile { get; set; }

    [ObservableProperty]
    public partial bool DeleteDownloadedFiles { get; set; }

    public string? SourcePath { get; init; }
    public bool HasSource => !string.IsNullOrWhiteSpace(SourcePath);
    public string PayloadSummary { get; init; } = string.Empty;
    public bool HasPayload { get; init; }

    internal static (int Count, long Size) DescribePayload(TorrentItem item)
    {
        var ids = item.CreatedFileIds;
        int count = 0;
        long size = 0;
        foreach (var path in item.CreatedPayloadPaths)
        {
            try
            {
                if (!ids.TryGetValue(path, out var id) || string.IsNullOrEmpty(id)
                    || !PathGuard.IsPathWithinDirectory(path, item.SavePath) || !File.Exists(path)) continue;
                using var handle = File.OpenHandle(path, share: FileShare.ReadWrite | FileShare.Delete);
                if (PayloadIdentity.Read(handle) != id) continue;
                size += RandomAccess.GetLength(handle);
                count++;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { }
        }
        return (count, size);
    }

    public DeleteTorrentDialogViewModel(string torrentName)
    {
        TorrentName = torrentName;
        // File deletion is opt-in for every removal.
    }

    /// <summary>
    /// Always allow the delete/remove action. When both checkboxes are unchecked
    /// the torrent is removed from the list without deleting any files.
    /// </summary>
    public bool CanDelete => true;
}
