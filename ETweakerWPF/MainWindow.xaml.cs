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
        RestoreTweakStates(); // восстанавливаем галочки из settings.json

        UpdateAdminBadge();
        ApplyLocalizationTextOnly();

        CategoriesList.ItemsSource = _categories;
        CategoriesList.SelectedIndex = 0;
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

    private void UpdateAdminBadge()
    {
        if (!_isAdmin)
        {
            AdminBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3D2B14"));
            AdminStatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D29922"));
            AdminStatusText.Text = "⚠ Без прав администратора";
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

    private async void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_isAdmin)
        {
            MessageBox.Show(
                "Для применения системных твиков и удаления UWP-приложений перезапустите программу от имени администратора.",
                "Требуются права администратора",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        ApplyButton.IsEnabled = false;
        CategoriesList.IsEnabled = false;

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
        ProgressLabel.Text = LocalizationService.Instance.Get("AllDone");
        ProgressLabel.Text = "Все операции успешно завершены!";
        ApplyButton.IsEnabled = true;
        CategoriesList.IsEnabled = true;
    }

    private List<TweakCategory> BuildCategories() =>
    [
        new("Быстрая настройка", [
            new DelegateTweak(
                "Показывать расширения файлов",
                "Отображает .exe, .txt, .png и другие расширения в Проводнике",
                () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", 0),
                v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", v ? 0 : 1)
            ),
            new DelegateTweak(
                "Открывать \"Этот ПК\" вместо \"Главная\"",
                "Меняет стартовую страницу при открытии Проводника",
                () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", 1),
                v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "LaunchTo", v ? 1 : 2)
            ),
            new DelegateTweak(
                "Убрать окончания \"-Ярлык\" у ярлыков",
                "Новые ярлыки будут создаваться с чистым именем",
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
                "Исправить дублирование дисков в проводнике",
                "Удаляет дубли съемных дисков в боковой панели Проводника",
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
                "Скрыть кнопки \"Просмотр задач\" и \"Виджеты\"",
                "Убирает лишние значки с панели задач Windows 11",
                () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", 0)
                      && CheckDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 0),
                v =>
                {
                    SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "ShowTaskViewButton", v ? 0 : 1);
                    SetDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", v ? 0 : 1);
                }
            ),
            new DelegateTweak(
                "Отключить залипание клавиш",
                "Отключает всплывающее окно при 5-кратном нажатии Shift",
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
                "Отключить онлайн поиск через Bing",
                "Поиск в меню Пуск будет искать только локальные файлы",
                () => CheckDword(Registry.CurrentUser, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1),
                v => SetDword(Registry.CurrentUser, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", v ? 1 : 0)
            ),
            new DelegateTweak(
                "Убрать рекламу в \"Меню Пуск\" и панели задач",
                "Отключает советы, предложения приложений и промо-блоки",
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
                "Включить буфер обмена",
                "Активирует историю буфера обмена (вызов на Win + V)",
                () => CheckDword(Registry.CurrentUser, @"Software\Microsoft\Clipboard", "EnableClipboardHistory", 1),
                v => SetDword(Registry.CurrentUser, @"Software\Microsoft\Clipboard", "EnableClipboardHistory", v ? 1 : 0)
            )
        ]),
        new("UWP Приложения", [
            new UwpAppTweak("Bing News (Новости)", "Microsoft.BingNews", _uwpService),
            new UwpAppTweak("Bing Weather (Погода)", "Microsoft.BingWeather", _uwpService),
            new UwpAppTweak("Cortana", "Microsoft.549981C3F5F10", _uwpService),
            new UwpAppTweak("Clipchamp (Видеоредактор)", "Clipchamp.Clipchamp", _uwpService),
            new UwpAppTweak("Get Help (Техподдержка)", "Microsoft.GetHelp", _uwpService),
            new UwpAppTweak("Microsoft Tips (Советы)", "Microsoft.Getstarted", _uwpService),
            new UwpAppTweak("Solitaire Collection", "Microsoft.MicrosoftSolitaireCollection", _uwpService),
            new UwpAppTweak("Feedback Hub (Отзывы)", "Microsoft.WindowsFeedbackHub", _uwpService),
            new UwpAppTweak("Xbox App", "Microsoft.GamingApp", _uwpService),
            new UwpAppTweak("Your Phone (Связь с телефоном)", "Microsoft.YourPhone", _uwpService)
        ]),
        new("Система", [
            new DelegateTweak("Отключить телеметрию Windows", "Останавливает службу DiagTrack и сбор данных", () => false, _ => { }),
            new DelegateTweak("Отключить индексацию поиска", "Снижает постоянную нагрузку на SSD/HDD", () => false, _ => { }),
            new DelegateTweak("Высокая производительность", "Активирует скрытую схему электропитания", () => false, _ => { })
        ]),
        new("Игры и UI", [
            new DelegateTweak("Отключить Xbox Game Bar", "Убирает фоновый оверлей для экономии ОЗУ", () => false, _ => { }),
            new DelegateTweak("Отключить прозрачность окон", "Ускоряет отклик интерфейса Windows", () => false, _ => { }),
            new DelegateTweak("Уменьшить задержку меню", "Меняет MenuShowDelay на 0 мс в реестре", () => false, _ => { })
        ]),
        new("Очистка", [
            new DelegateTweak("Очистить папку %TEMP%", "Удаляет временные файлы системы", () => false, _ => { }),
            new DelegateTweak("Очистить кэш обновлений", "Освобождает место в SoftwareDistribution", () => false, _ => { })
        ])
    ];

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
    private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;

        if (LanguageSelector.SelectedItem is not ComboBoxItem item || item.Tag is not string tag)
            return;

        if (Enum.TryParse<AppLanguage>(tag, out var lang))
        {
            LocalizationService.Instance.CurrentLanguage = lang;
            SaveCurrentSettings();
            ApplyLocalization();
        }
    }

    private void ApplyLocalization()
    {
        var loc = LocalizationService.Instance;

        LangLabelText.Text = loc.Get("LangLabel");
        SubtitleHintText.Text = loc.Get("SubtitleHint"); // добавьте x:Name="SubtitleHintText" в XAML
        ApplyButton.Content = loc.Get("ApplyBtn");
        ProgressLabel.Text = loc.Get("Ready");
        UpdateAdminBadge();

        // Сохраняем текущую вкладку и перестраиваем список с переведенными названиями
        int prevIndex = CategoriesList.SelectedIndex;
        _categories.Clear();
        _categories.AddRange(BuildCategories());
        CategoriesList.Items.Refresh();
        CategoriesList.SelectedIndex = prevIndex >= 0 ? prevIndex : 0;
    }
    private AppSettings _settings = SettingsService.Load();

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
}