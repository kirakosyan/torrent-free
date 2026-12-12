using TorrentFree.Models;

namespace TorrentFree;

public partial class DeleteTorrentDialogPage : ContentPage
{
    private readonly TaskCompletionSource<DeleteTorrentDialogResult?> _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public DeleteTorrentDialogPage(TorrentItem torrent, (int Count, long Size) payload)
    {
        InitializeComponent();
        ViewModel = new DeleteTorrentDialogViewModel(torrent.Name)
        {
            SourcePath = torrent.TorrentFilePath,
            HasPayload = payload.Count != 0,
            PayloadSummary = $"{TorrentItem.FormatBytes(payload.Size)} · {Services.LocalizationResourceManager.Instance["FilesCountLabel"]} {payload.Count}\n{torrent.DownloadedFilePath}"
        };
        BindingContext = ViewModel;
    }

    public Task<DeleteTorrentDialogResult?> Result => _tcs.Task;

    public DeleteTorrentDialogViewModel ViewModel { get; }

    private void OnPayloadTapped(object sender, TappedEventArgs args)
    {
        if (ViewModel.HasPayload) ViewModel.DeleteDownloadedFiles = !ViewModel.DeleteDownloadedFiles;
    }
    private void OnSourceTapped(object sender, TappedEventArgs args) => ViewModel.DeleteTorrentFile = !ViewModel.DeleteTorrentFile;

    partial void AttachEscape();
    partial void DetachEscape();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AttachEscape();
    }

    protected override void OnDisappearing()
    {
        DetachEscape();
        base.OnDisappearing();

        // If the modal was dismissed via system gestures/back, complete the awaiting task.
        Dispatcher.Dispatch(() =>
        {
            if (!Navigation.ModalStack.Contains(this))
            {
                _tcs.TrySetResult(null);
            }
        });
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        _tcs.TrySetResult(null);
        try
        {
            if (Navigation.ModalStack.Contains(this))
            {
                await Navigation.PopModalAsync();
            }
        }
        catch (Exception ex)
        {
            // async void: an unhandled exception here would crash the app. The result is
            // already delivered via _tcs above, so a failed pop is safe to just log.
            System.Diagnostics.Debug.WriteLine($"Delete dialog cancel dismiss error: {ex}");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var result = new DeleteTorrentDialogResult(ViewModel.DeleteTorrentFile, ViewModel.DeleteDownloadedFiles);
        _tcs.TrySetResult(result);
        try
        {
            if (Navigation.ModalStack.Contains(this))
            {
                await Navigation.PopModalAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Delete dialog dismiss error: {ex}");
        }
    }
}
