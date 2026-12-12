using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace TorrentFree.Services;

/// <summary>
/// Singleton that wraps the resource manager and implements <see cref="INotifyPropertyChanged"/>
/// so XAML bindings via the indexer auto-refresh when the culture changes.
/// </summary>
public sealed class LocalizationResourceManager : INotifyPropertyChanged
{
    private static readonly Lazy<LocalizationResourceManager> _lazy = new(() => new LocalizationResourceManager());

    public static LocalizationResourceManager Instance => _lazy.Value;

    /// <summary>
    /// The system UI culture captured from the OS, independent of any runtime overrides.
    /// Use this to revert to the user's original preferred language ("System Default").
    /// </summary>
    public static readonly CultureInfo OriginalSystemCulture = CultureInfo.CurrentUICulture;

    private readonly ResourceManager _resourceManager;
    private CultureInfo _culture = ResourceCulture(CultureInfo.CurrentUICulture);

    // ResourceManager probes parents, never siblings (e.g. de-AT cannot find de-DE).
    // Only redirect the UI lookup. Keep the user's regional number and date formats.
    internal static CultureInfo ResourceCulture(CultureInfo culture)
    {
        var locale = culture.TwoLetterISOLanguageName switch
        {
            "cs" => "cs-CZ", "da" => "da-DK", "de" => "de-DE", "fi" => "fi-FI",
            "hu" => "hu-HU", "it" => "it-IT", "ja" => "ja-JP", "ko" => "ko-KR",
            "no" or "nb" => "nb-NO", "nl" => "nl-NL", "pl" => "pl-PL", "pt" => "pt-BR",
            "zh" when culture.Name is "zh" or "zh-SG" or "zh-CN" or "zh-Hans"
                || culture.Name.StartsWith("zh-Hans-", StringComparison.OrdinalIgnoreCase) => "zh-CN",
            _ => null
        };
        return locale is null ? culture : CultureInfo.GetCultureInfo(locale);
    }

    private LocalizationResourceManager()
    {
        _resourceManager = new ResourceManager(
            "TorrentFree.Resources.Strings.AppResources",
            typeof(LocalizationResourceManager).Assembly);
    }

    /// <summary>
    /// Indexer used by XAML bindings: <c>{Binding [Key], Source={x:Static ...}}</c>.
    /// </summary>
    public string this[string key] =>
        _resourceManager.GetString(key, _culture) ?? key;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Sets the active culture and raises <see cref="PropertyChanged"/> so every binding re-evaluates.
    /// </summary>
    public void SetCulture(CultureInfo culture)
    {
        _culture = ResourceCulture(culture);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }
}
