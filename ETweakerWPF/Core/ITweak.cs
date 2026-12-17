using System.ComponentModel;

namespace ETweakerWPF.Core;

public interface ITweak : INotifyPropertyChanged
{
    string Title { get; }
    string Description { get; }
    bool IsEnabled { get; set; }

    string StatusBadge { get; }
    string StatusColorHex { get; }
    string GetActionVerb();
    void Apply();
    void RefreshState();
}