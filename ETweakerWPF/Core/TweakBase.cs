using System.ComponentModel;
using System.Runtime.CompilerServices;
using ETweakerWPF.Services;

namespace ETweakerWPF.Core;

public abstract class TweakBase(string title, string description) : ITweak
{
    private bool _isEnabled;

    public string Title { get; } = title;
    public string Description { get; } = description;

    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (_isEnabled == value) return;
            _isEnabled = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusBadge));
            OnPropertyChanged(nameof(StatusColorHex));
        }
    }

    public virtual string StatusBadge =>
        IsEnabled
            ? LocalizationService.Instance.Get("BadgeOn")
            : LocalizationService.Instance.Get("BadgeOff");

    public virtual string StatusColorHex => IsEnabled ? "#2ECC71" : "#7F8C8D";
    public virtual string GetActionVerb() => LocalizationService.Instance.Get("VerbProcess");

    public abstract void Apply();
    public abstract void RefreshState();

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}