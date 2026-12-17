using ETweakerWPF.Core;

namespace ETweakerWPF.Core;

public sealed record TweakCategory(string Name, IReadOnlyList<ITweak> Tweaks);