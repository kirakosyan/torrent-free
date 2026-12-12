using Microsoft.UI.Xaml.Input;

namespace TorrentFree;

public partial class DeleteTorrentDialogPage
{
    private readonly Microsoft.UI.Xaml.Input.KeyboardAccelerator _escape = new() { Key = global::Windows.System.VirtualKey.Escape };

    partial void AttachEscape()
    {
        if (Handler?.PlatformView is not Microsoft.UI.Xaml.UIElement view) return;
        _escape.Invoked += OnEscape;
        view.KeyboardAccelerators.Add(_escape);
    }

    partial void DetachEscape()
    {
        _escape.Invoked -= OnEscape;
        if (Handler?.PlatformView is Microsoft.UI.Xaml.UIElement view) view.KeyboardAccelerators.Remove(_escape);
    }

    private void OnEscape(Microsoft.UI.Xaml.Input.KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
    {
        args.Handled = true;
        OnCancelClicked(this, EventArgs.Empty);
    }
}
