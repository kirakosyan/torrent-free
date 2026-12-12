using TorrentFree.Services;

namespace TorrentFree;

public partial class AboutPage : ContentPage
{
    private readonly IAppStore _appStore;
    private bool _openingLink;
    private bool _closing;

    public AboutPage(string aboutMessage, IAppStore appStore)
    {
        InitializeComponent();
        _appStore = appStore;
        AboutMessageLabel.Text = aboutMessage;
#if WINDOWS
        AboutActions.Add(new WindowsDonationPanel(this));
#endif
#if !WINDOWS && !ANDROID
        FeedbackButton.IsVisible = false;
#endif
    }

    private async void OnCopyDiagnosticsClicked(object sender, EventArgs args)
    {
        try
        {
            var report = await AppDiagnostics.GetSupportSummaryAsync();
            await Clipboard.Default.SetTextAsync(report);
            await DisplayAlertAsync(LocalizationResourceManager.Instance["CopyDiagnostics"], report, LocalizationResourceManager.Instance["OK"]);
        }
        catch (Exception ex) { AppDiagnostics.Record("Support.Copy", ex); }
    }

    private async void OnFeedbackClicked(object? sender, EventArgs e) =>
        await OpenExternalActionAsync(FeedbackButton, () => _appStore.OpenReviewPageAsync(), "StoreActionError");

    internal async Task OpenExternalActionAsync(Button button, Func<Task<bool>> open, string errorResource)
    {
        if (_openingLink) return;
        _openingLink = true;
        button.IsEnabled = false;
        try
        {
            if (await open()) return;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Opening About page link failed: {ex}");
        }
        finally
        {
            _openingLink = false;
            button.IsEnabled = true;
        }

        try
        {
            await DisplayAlertAsync(
                LocalizationResourceManager.Instance["AboutTitle"],
                LocalizationResourceManager.Instance[errorResource],
                LocalizationResourceManager.Instance["OK"]);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Showing About page link error failed: {ex}");
        }
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        if (_closing) return;
        _closing = true;
        try
        {
            if (Navigation.ModalStack.LastOrDefault() == this)
                await Navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Closing About page failed: {ex}");
        }
        finally
        {
            _closing = false;
        }
    }
}
