using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using ETweakerWPF.Core;
using ETweakerWPF.Services;
using ETweakerWPF.Tweaks;

namespace ETweakerWPF;

public partial class MainWindow : Window
{
    private readonly UwpService _uwpService = new();
    private readonly List<TweakCategory> _categories;
    private readonly bool _isAdmin = SystemInfoService.IsRunAsAdministrator();
    private AppSettings _settings = SettingsService.Load();

    public MainWindow()
    {
        InitializeComponent();

        _uwpService.RefreshInstalledPackages();

        // Восстанавливаем сохранённый язык
        if (Enum.TryParse<AppLanguage>(_settings.Language, out var savedLang))
        {
            LocalizationService.Instance.CurrentLanguage = savedLang;
            LanguageSelector.SelectedIndex = savedLang switch
            {
                AppLanguage.Ru => 0,
                AppLanguage.Uk => 1,
                AppLanguage.En => 2,
                _ => 0
            };
        }

        _categories = BuildCategories();
        RestoreTweakStates();

        UpdateAdminBadge();
        ApplyLocalizationTextOnly();

        CategoriesList.ItemsSource = _categories;
        CategoriesList.SelectedIndex = 0;
    }

    private void UpdateAdminBadge()
    {
        var loc = LocalizationService.Instance;

        if (_isAdmin)
        {
            AdminBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#162B1D"));
            AdminStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3FB950"));
            AdminStatusText.Text = loc.Get("AdminOk");
        }
        else
        {
            AdminBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3D2B14"));
            AdminStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D29922"));
            AdminStatusText.Text = loc.Get("AdminWarn");
        }
    }

    private void CategoriesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategoriesList.SelectedItem is TweakCategory category)
        {
            CategoryTitle.Text = category.Name;
            TweaksList.ItemsSource = category.Tweaks;
        }
    }

    private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;

        if (LanguageSelector.SelectedItem is not ComboBoxItem item || item.Tag is not string tag)
            return;

        if (Enum.TryParse<AppLanguage>(tag, out var lang))
        {
            LocalizationService.Instance.CurrentLanguage = lang;
            ApplyLocalization();
            SaveCurrentSettings();
        }
    }

    private void ApplyLocalizationTextOnly()
    {
        var loc = LocalizationService.Instance;

        LangLabelText.Text = loc.Get("LangLabel");
        SubtitleHintText.Text = loc.Get("SubtitleHint");
        ApplyButton.Content = loc.Get("ApplyBtn");
        ProgressLabel.Text = loc.Get("Ready");
        UpdateAdminBadge();
    }

    private void ApplyLocalization()
    {
        ApplyLocalizationTextOnly();

        // Сохраняем текущую вкладку и перестраиваем список с переведёнными названиями
        int prevIndex = CategoriesList.SelectedIndex;
        _categories.Clear();
        _categories.AddRange(BuildCategories());
        RestoreTweakStates();
        CategoriesList.Items.Refresh();
        CategoriesList.SelectedIndex = prevIndex >= 0 ? prevIndex : 0;
    }

    private void RestoreTweakStates()
    {
        foreach (var tweak in _categories.SelectMany(c => c.Tweaks))
        {
            if (_settings.TweakStates.TryGetValue(tweak.Title, out bool isEnabled))
            {
                tweak.IsEnabled = isEnabled;
            }
        }
    }

    private void SaveCurrentSettings()
    {
        _settings.Language = LocalizationService.Instance.CurrentLanguage.ToString();

        foreach (var tweak in _categories.SelectMany(c => c.Tweaks))
        {
            _settings.TweakStates[tweak.Title] = tweak.IsEnabled;
        }

        SettingsService.Save(_settings);
    }

    private async void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        var loc = LocalizationService.Instance;

        if (!_isAdmin)
        {
            MessageBox.Show(
                loc.Get("AdminMsgText"),
                loc.Get("AdminMsgTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        ApplyButton.IsEnabled = false;
        CategoriesList.IsEnabled = false;
        LanguageSelector.IsEnabled = false;

        var allTweaks = _categories.SelectMany(c => c.Tweaks).ToList();
        int total = allTweaks.Count;

        for (int i = 0; i < total; i++)
        {
            var item = allTweaks[i];
            ProgressLabel.Text = $"{item.GetActionVerb()}: {item.Title}";

            await Task.Run(() =>
            {
                try { item.Apply(); }
                catch { }
            });

            ApplyProgressBar.Value = Math.Round(((i + 1) / (double)total) * 100);
        }

        await Task.Run(() => _uwpService.RefreshInstalledPackages());
        foreach (var item in allTweaks)
        {
            item.RefreshState();
        }

        SaveCurrentSettings();
        ProgressLabel.Text = loc.Get("AllDone");
        ApplyButton.IsEnabled = true;
        CategoriesList.IsEnabled = true;
        LanguageSelector.IsEnabled = true;
    }

    private List<TweakCategory> BuildCategories()
    {
        var loc = LocalizationService.Instance;

        return
        [
            new(loc.Get("CatQuick"), [
                new DelegateTweak(
                    loc.Get("TwExtTitle"),
                    loc.Get("TwExtDesc"),
                    () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", 0),
                    v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", v ? 0 : 1)
                ),
                new DelegateTweak(
                    loc.Get("TwThisPcTitle"),
                    loc.Get("TwThisPcDesc"),
                    () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", 1),
                    v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", v ? 1 : 2)
                ),
                new DelegateTweak(
                    loc.Get("TwShortcutTitle"),
                    loc.Get("TwShortcutDesc"),
                    () =>
                    {
                        if (!OperatingSystem.IsWindows()) return false;
                        using var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                        return k?.GetValue("link") is byte[] b && b.Length == 4 && b.All(x => x == 0);
                    },
                    v =>
                    {
                        if (!OperatingSystem.IsWindows()) return;
                        using var k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer");
                        k.SetValue("link", v ? new byte[] { 0, 0, 0, 0 } : new byte[] { 0x1e, 0, 0, 0 }, RegistryValueKind.Binary);
                    }
                ),
                new DelegateTweak(
                    loc.Get("TwDupDrivesTitle"),
                    loc.Get("TwDupDrivesDesc"),
                    () =>
                    {
                        if (!OperatingSystem.IsWindows()) return false;
                        using var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Desktop\NameSpace\DelegateFolders\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}");
                        return k is null;
                    },
                    v =>
                    {
                        if (!OperatingSystem.IsWindows()) return;
                        const string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Desktop\NameSpace\DelegateFolders\{F5FB2C77-0E2F-4A16-A381-3E560C68BC83}";
                        if (v) Registry.LocalMachine.DeleteSubKeyTree(path, false);
                        else { using var k = Registry.LocalMachine.CreateSubKey(path); k.SetValue("", "Removable Drives"); }
                    }
                ),
                new WindowsUpdateTweak(),
                new DelegateTweak(
                    loc.Get("TwTaskbarTitle"),
                    loc.Get("TwTaskbarDesc"),
                    () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", 0)
                          && CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 0),
                    v =>
                    {
                        SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", v ? 0 : 1);
                        SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", v ? 0 : 1);
                    }
                ),
                new DelegateTweak(
                    loc.Get("TwStickyTitle"),
                    loc.Get("TwStickyDesc"),
                    () =>
                    {
                        if (!OperatingSystem.IsWindows()) return false;
                        using var k = Registry.CurrentUser.OpenSubKey(@"Control Panel\Accessibility\StickyKeys");
                        return k?.GetValue("Flags")?.ToString() == "506";
                    },
                    v =>
                    {
                        if (!OperatingSystem.IsWindows()) return;
                        using var k = Registry.CurrentUser.CreateSubKey(@"Control Panel\Accessibility\StickyKeys");
                        k.SetValue("Flags", v ? "506" : "510", RegistryValueKind.String);
                    }
                ),
                new DelegateTweak(
                    loc.Get("TwBingTitle"),
                    loc.Get("TwBingDesc"),
                    () => CheckDword(Registry.CurrentUser, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1),
                    v => SetDword(Registry.CurrentUser, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", v ? 1 : 0)
                ),
                new DelegateTweak(
                    loc.Get("TwStartAdsTitle"),
                    loc.Get("TwStartAdsDesc"),
                    () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", 0),
                    v =>
                    {
                        int val = v ? 0 : 1;
                        const string path = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
                        SetDword(Registry.CurrentUser, path, "SystemPaneSuggestionsEnabled", val);
                        SetDword(Registry.CurrentUser, path, "SubscribedContent-338388Enabled", val);
                        SetDword(Registry.CurrentUser, path, "SubscribedContent-338389Enabled", val);
                        SetDword(Registry.CurrentUser, path, "SubscribedContent-353694Enabled", val);
                        SetDword(Registry.CurrentUser, path, "SubscribedContent-353696Enabled", val);
                    }
                ),
                new ChkdskTimeoutTweak(),
                new DelegateTweak(
                    loc.Get("TwClipTitle"),
                    loc.Get("TwClipDesc"),
                    () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Clipboard", "EnableClipboardHistory", 1),
                    v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Clipboard", "EnableClipboardHistory", v ? 1 : 0)
                )
            ]),
            new(loc.Get("CatUwp"), [
                new UwpAppTweak(loc.Get("UwpBingNews"), "Microsoft.BingNews", _uwpService),
                new UwpAppTweak(loc.Get("UwpBingWeather"), "Microsoft.BingWeather", _uwpService),
                new UwpAppTweak(loc.Get("UwpCortana"), "Microsoft.549981C3F5F10", _uwpService),
                new UwpAppTweak(loc.Get("UwpClipchamp"), "Clipchamp.Clipchamp", _uwpService),
                new UwpAppTweak(loc.Get("UwpGetHelp"), "Microsoft.GetHelp", _uwpService),
                new UwpAppTweak(loc.Get("UwpTips"), "Microsoft.Getstarted", _uwpService),
                new UwpAppTweak(loc.Get("UwpSolitaire"), "Microsoft.MicrosoftSolitaireCollection", _uwpService),
                new UwpAppTweak(loc.Get("UwpFeedback"), "Microsoft.WindowsFeedbackHub", _uwpService),
                new UwpAppTweak(loc.Get("UwpXbox"), "Microsoft.GamingApp", _uwpService),
                new UwpAppTweak(loc.Get("UwpYourPhone"), "Microsoft.YourPhone", _uwpService)
            ]),
            new(loc.Get("CatSystem"), [
                new DelegateTweak(loc.Get("TwTelemetryTitle"), loc.Get("TwTelemetryDesc"), () => false, _ => { }),
                new DelegateTweak(loc.Get("TwIndexingTitle"), loc.Get("TwIndexingDesc"), () => false, _ => { }),
                new DelegateTweak(loc.Get("TwHighPerfTitle"), loc.Get("TwHighPerfDesc"), () => false, _ => { })
            ]),
            new(loc.Get("CatGames"), [
                new DelegateTweak(loc.Get("TwGameBarTitle"), loc.Get("TwGameBarDesc"), () => false, _ => { }),
                new DelegateTweak(loc.Get("TwTransparencyTitle"), loc.Get("TwTransparencyDesc"), () => false, _ => { }),
                new DelegateTweak(loc.Get("TwMenuDelayTitle"), loc.Get("TwMenuDelayDesc"), () => false, _ => { })
            ]),
            new(loc.Get("CatCleanup"), [
                new DelegateTweak(loc.Get("TwCleanTempTitle"), loc.Get("TwCleanTempDesc"), () => false, _ => { }),
                new DelegateTweak(loc.Get("TwCleanUpdateTitle"), loc.Get("TwCleanUpdateDesc"), () => false, _ => { })
            ])
        ];
    }

    private static bool CheckDword(RegistryKey root, string path, string name, int expected)
    {
        if (!OperatingSystem.IsWindows()) return false;
        try
        {
            using var key = root.OpenSubKey(path);
            return key?.GetValue(name) is int val && val == expected;
        }
        catch { return false; }
    }

    private static void SetDword(RegistryKey root, string path, string name, int value)
    {
        if (!OperatingSystem.IsWindows()) return;
        using var key = root.CreateSubKey(path);
        key.SetValue(name, value, RegistryValueKind.DWord);
    }
}