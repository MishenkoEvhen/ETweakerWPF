using ETweakerWPF.Core;
using ETweakerWPF.Services;

namespace ETweakerWPF.Tweaks;

public sealed class UwpAppTweak : TweakBase
{
    private readonly UwpService _uwpService;
    public string PackageName { get; }
    public bool IsInstalled { get; private set; }

    public UwpAppTweak(string displayName, string packageName, UwpService uwpService)
        : base(displayName, string.Format(LocalizationService.Instance.Get("UwpDescFormat"), packageName))
    {
        PackageName = packageName;
        _uwpService = uwpService;
        RefreshState();
    }

    public override string StatusBadge =>
        IsEnabled
            ? LocalizationService.Instance.Get("BadgeRemove")
            : (IsInstalled
                ? LocalizationService.Instance.Get("BadgeInstalled")
                : LocalizationService.Instance.Get("BadgeMissing"));

    public override string StatusColorHex =>
        IsEnabled ? "#E74C3C" : (IsInstalled ? "#2ECC71" : "#7F8C8D");

    public override string GetActionVerb() =>
        IsEnabled
            ? LocalizationService.Instance.Get("VerbRemove")
            : LocalizationService.Instance.Get("VerbSkip");

    public override void RefreshState()
    {
        IsInstalled = _uwpService.IsInstalled(PackageName);
        if (!IsInstalled) IsEnabled = false;
        OnPropertyChanged(nameof(StatusBadge));
        OnPropertyChanged(nameof(StatusColorHex));
    }

    public override void Apply()
    {
        if (IsEnabled && IsInstalled)
        {
            _uwpService.RemovePackage(PackageName);
        }
    }
}