using System.ComponentModel;

namespace ETweakerWPF.Services;

public enum AppLanguage
{
    Ru,
    Uk,
    En
}

public sealed class LocalizationService : INotifyPropertyChanged
{
    public static LocalizationService Instance { get; } = new();

    private AppLanguage _currentLanguage = AppLanguage.Ru;
    public AppLanguage CurrentLanguage
    {
        get => _currentLanguage;
        set
        {
            if (_currentLanguage == value) return;
            _currentLanguage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
            LanguageChanged?.Invoke();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? LanguageChanged;

    public string Get(string key)
    {
        if (Translations.TryGetValue(_currentLanguage, out var dict) && dict.TryGetValue(key, out var val))
            return val;

        // Если ключа нет, возвращаем сам ключ (удобно для отладки)
        return key;
    }

    private static readonly Dictionary<AppLanguage, Dictionary<string, string>> Translations = new()
    {
        [AppLanguage.Ru] = new()
        {
            ["AppTitle"] = "SYSTEM TWEAKER",
            ["AppSubTitle"] = "PRO • WPF .NET 11",
            ["AdminOk"] = "✔ Администратор",
            ["AdminWarn"] = "⚠ Без прав администратора",
            ["SubtitleHint"] = "Выберите нужные параметры и нажмите «Применить изменения»",
            ["ApplyBtn"] = "Применить изменения",
            ["Ready"] = "Готов к работе",
            ["AllDone"] = "Все операции успешно завершены!",
            ["AdminMsgTitle"] = "Требуются права администратора",
            ["AdminMsgText"] = "Для применения системных твиков перезапустите программу от имени администратора.",
            ["BadgeOn"] = "ВКЛ",
            ["BadgeOff"] = "ВЫКЛ",
            ["BadgeRemove"] = "УДАЛ",
            ["BadgeInstalled"] = "УСТ",
            ["BadgeMissing"] = "НЕТ",
            ["VerbProcess"] = "Обработка",
            ["VerbRemove"] = "Удаление",
            ["VerbSkip"] = "Пропуск",
            ["LangLabel"] = "Язык",

            // Категории
            ["CatQuick"] = "Быстрая настройка",
            ["CatUwp"] = "UWP Приложения",
            ["CatSystem"] = "Система",
            ["CatGames"] = "Игры и UI",
            ["CatCleanup"] = "Очистка",

            // Твики
            ["TwExtTitle"] = "Показывать расширения файлов",
            ["TwExtDesc"] = "Отображает .exe, .txt, .png и другие расширения в Проводнике",
            ["TwThisPcTitle"] = "Открывать \"Этот ПК\" вместо \"Главная\"",
            ["TwThisPcDesc"] = "Меняет стартовую страницу при открытии Проводника",
            ["TwShortcutTitle"] = "Убрать окончания \"-Ярлык\" у ярлыков",
            ["TwShortcutDesc"] = "Новые ярлыки будут создаваться с чистым именем",
            ["TwDupDrivesTitle"] = "Исправить дублирование дисков в проводнике",
            ["TwDupDrivesDesc"] = "Удаляет дубли съемных дисков в боковой панели Проводника",
            ["TwWinUpdateTitle"] = "Приостановить службу Windows Update",
            ["TwWinUpdateDesc"] = "Останавливает службу wuauserv и блокирует автообновление",
            ["TwTaskbarTitle"] = "Скрыть кнопки \"Просмотр задач\" и \"Виджеты\"",
            ["TwTaskbarDesc"] = "Убирает лишние значки с панели задач Windows 11",
            ["TwStickyTitle"] = "Отключить залипание клавиш",
            ["TwStickyDesc"] = "Отключает всплывающее окно при 5-кратном нажатии Shift",
            ["TwBingTitle"] = "Отключить онлайн поиск через Bing",
            ["TwBingDesc"] = "Поиск в меню Пуск будет искать только локальные файлы",
            ["TwStartAdsTitle"] = "Убрать рекламу в \"Меню Пуск\" и панели задач",
            ["TwStartAdsDesc"] = "Отключает советы, предложения приложений и промо-блоки",
            ["TwChkdskTitle"] = "Установить тайм-аут для Chkdsk на 1 минуту",
            ["TwChkdskDesc"] = "Время ожидания перед проверкой диска при загрузке (60 сек)",
            ["TwClipTitle"] = "Включить буфер обмена",
            ["TwClipDesc"] = "Активирует историю буфера обмена (вызов на Win + V)",
            // [AppLanguage.Ru]
            // UWP Приложения
            ["UwpDescFormat"] = "Пакет: {0} (отметьте УДАЛ для удаления)",
            ["UwpBingNews"] = "Bing News (Новости)",
            ["UwpBingWeather"] = "Bing Weather (Погода)",
            ["UwpCortana"] = "Cortana",
            ["UwpClipchamp"] = "Clipchamp (Видеоредактор)",
            ["UwpGetHelp"] = "Get Help (Техподдержка)",
            ["UwpTips"] = "Microsoft Tips (Советы)",
            ["UwpSolitaire"] = "Solitaire Collection",
            ["UwpFeedback"] = "Feedback Hub (Отзывы)",
            ["UwpXbox"] = "Xbox App",
            ["UwpYourPhone"] = "Your Phone (Связь с телефоном)",

            // Система
            ["TwTelemetryTitle"] = "Отключить телеметрию Windows",
            ["TwTelemetryDesc"] = "Останавливает службу DiagTrack и сбор данных",
            ["TwIndexingTitle"] = "Отключить индексацию поиска",
            ["TwIndexingDesc"] = "Снижает постоянную нагрузку на SSD/HDD",
            ["TwHighPerfTitle"] = "Высокая производительность",
            ["TwHighPerfDesc"] = "Активирует скрытую схему электропитания",

            // Игры и UI
            ["TwGameBarTitle"] = "Отключить Xbox Game Bar",
            ["TwGameBarDesc"] = "Убирает фоновый оверлей для экономии ОЗУ",
            ["TwTransparencyTitle"] = "Отключить прозрачность окон",
            ["TwTransparencyDesc"] = "Ускоряет отклик интерфейса Windows",
            ["TwMenuDelayTitle"] = "Уменьшить задержку меню",
            ["TwMenuDelayDesc"] = "Меняет MenuShowDelay на 0 мс в реестре",

            // Очистка
            ["TwCleanTempTitle"] = "Очистить папку %TEMP%",
            ["TwCleanTempDesc"] = "Удаляет временные файлы системы",
            ["TwCleanUpdateTitle"] = "Очистить кэш обновлений",
            ["TwCleanUpdateDesc"] = "Освобождает место в SoftwareDistribution"
        },

        [AppLanguage.Uk] = new()
        {
            ["AppTitle"] = "SYSTEM TWEAKER",
            ["AppSubTitle"] = "PRO • WPF .NET 11",
            ["AdminOk"] = "✔ Адміністратор",
            ["AdminWarn"] = "⚠ Без прав адміністратора",
            ["SubtitleHint"] = "Виберіть потрібні параметри та натисніть «Застосувати зміни»",
            ["ApplyBtn"] = "Застосувати зміни",
            ["Ready"] = "Готовий до роботи",
            ["AllDone"] = "Усі операції успішно завершено!",
            ["AdminMsgTitle"] = "Потрібні права адміністратора",
            ["AdminMsgText"] = "Для застосування системних твіків перезапустіть програму від імені адміністратора.",
            ["BadgeOn"] = "УВІМК",
            ["BadgeOff"] = "ВИМК",
            ["BadgeRemove"] = "ВИДАЛ",
            ["BadgeInstalled"] = "ВСТ",
            ["BadgeMissing"] = "НЕМА",
            ["VerbProcess"] = "Обробка",
            ["VerbRemove"] = "Видалення",
            ["VerbSkip"] = "Пропуск",
            ["LangLabel"] = "Мова",

            // Категорії
            ["CatQuick"] = "Швидке налаштування",
            ["CatUwp"] = "UWP Програми",
            ["CatSystem"] = "Система",
            ["CatGames"] = "Ігри та UI",
            ["CatCleanup"] = "Очищення",

            // Твіки
            ["TwExtTitle"] = "Показувати розширення файлів",
            ["TwExtDesc"] = "Відображає .exe, .txt, .png та інші розширення у Провіднику",
            ["TwThisPcTitle"] = "Відкривати \"Цей ПК\" замість \"Головна\"",
            ["TwThisPcDesc"] = "Змінює стартову сторінку при відкритті Провідника",
            ["TwShortcutTitle"] = "Прибрати закінчення \"-Ярлик\" у ярликів",
            ["TwShortcutDesc"] = "Нові ярлики створюватимуться з чистим іменем",
            ["TwDupDrivesTitle"] = "Виправити дублювання дисків у провіднику",
            ["TwDupDrivesDesc"] = "Видаляє дублікати знімних дисків у бічній панелі Провідника",
            ["TwWinUpdateTitle"] = "Призупинити службу Windows Update",
            ["TwWinUpdateDesc"] = "Зупиняє службу wuauserv та блокує автооновлення",
            ["TwTaskbarTitle"] = "Приховати кнопки \"Перегляд завдань\" і \"Віджети\"",
            ["TwTaskbarDesc"] = "Прибирає зайві значки з панелі завдань Windows 11",
            ["TwStickyTitle"] = "Вимкнути залипання клавіш",
            ["TwStickyDesc"] = "Вимикає спливаюче вікно при 5-кратному натисканні Shift",
            ["TwBingTitle"] = "Вимкнути онлайн-пошук через Bing",
            ["TwBingDesc"] = "Пошук у меню Пуск шукатиме лише локальні файли",
            ["TwStartAdsTitle"] = "Прибрати рекламу в \"Меню Пуск\" і панелі завдань",
            ["TwStartAdsDesc"] = "Вимикає поради, пропозиції програм та промо-блоки",
            ["TwChkdskTitle"] = "Встановити тайм-аут для Chkdsk на 1 хвилину",
            ["TwChkdskDesc"] = "Час очікування перед перевіркою диска при завантаженні (60 сек)",
            ["TwClipTitle"] = "Увімкнути буфер обміну",
            ["TwClipDesc"] = "Активує історію буфера обміну (виклик на Win + V)",
            // [AppLanguage.Uk]
            // UWP Програми
            ["UwpDescFormat"] = "Пакет: {0} (позначте ВИДАЛ для видалення)",
            ["UwpBingNews"] = "Bing News (Новини)",
            ["UwpBingWeather"] = "Bing Weather (Погода)",
            ["UwpCortana"] = "Cortana",
            ["UwpClipchamp"] = "Clipchamp (Відеоредактор)",
            ["UwpGetHelp"] = "Get Help (Техпідтримка)",
            ["UwpTips"] = "Microsoft Tips (Поради)",
            ["UwpSolitaire"] = "Solitaire Collection",
            ["UwpFeedback"] = "Feedback Hub (Відгуки)",
            ["UwpXbox"] = "Xbox App",
            ["UwpYourPhone"] = "Your Phone (Зв'язок із телефоном)",

            // Система
            ["TwTelemetryTitle"] = "Вимкнути телеметрію Windows",
            ["TwTelemetryDesc"] = "Зупиняє службу DiagTrack та збір даних",
            ["TwIndexingTitle"] = "Вимкнути індексацію пошуку",
            ["TwIndexingDesc"] = "Знижує постійне навантаження на SSD/HDD",
            ["TwHighPerfTitle"] = "Висока продуктивність",
            ["TwHighPerfDesc"] = "Активує приховану схему електроживлення",

            // Ігри та UI
            ["TwGameBarTitle"] = "Вимкнути Xbox Game Bar",
            ["TwGameBarDesc"] = "Прибирає фоновий оверлей для економії ОЗП",
            ["TwTransparencyTitle"] = "Вимкнути прозорість вікон",
            ["TwTransparencyDesc"] = "Прискорює відгук інтерфейсу Windows",
            ["TwMenuDelayTitle"] = "Зменшити затримку меню",
            ["TwMenuDelayDesc"] = "Змінює MenuShowDelay на 0 мс у реєстрі",

            // Очищення
            ["TwCleanTempTitle"] = "Очистити папку %TEMP%",
            ["TwCleanTempDesc"] = "Видаляє тимчасові файли системи",
            ["TwCleanUpdateTitle"] = "Очистити кеш оновлень",
            ["TwCleanUpdateDesc"] = "Звільняє місце у SoftwareDistribution"
        },

        [AppLanguage.En] = new()
        {
            ["AppTitle"] = "SYSTEM TWEAKER",
            ["AppSubTitle"] = "PRO • WPF .NET 11",
            ["AdminOk"] = "✔ Administrator",
            ["AdminWarn"] = "⚠ Not running as Admin",
            ["SubtitleHint"] = "Select desired options and click \"Apply Changes\"",
            ["ApplyBtn"] = "Apply Changes",
            ["Ready"] = "Ready",
            ["AllDone"] = "All operations completed successfully!",
            ["AdminMsgTitle"] = "Administrator Rights Required",
            ["AdminMsgText"] = "Please restart the application as Administrator to apply system tweaks.",
            ["BadgeOn"] = "ON",
            ["BadgeOff"] = "OFF",
            ["BadgeRemove"] = "DEL",
            ["BadgeInstalled"] = "INST",
            ["BadgeMissing"] = "NONE",
            ["VerbProcess"] = "Processing",
            ["VerbRemove"] = "Removing",
            ["VerbSkip"] = "Skipping",
            ["LangLabel"] = "Language",

            // Categories
            ["CatQuick"] = "Quick Setup",
            ["CatUwp"] = "UWP Apps",
            ["CatSystem"] = "System",
            ["CatGames"] = "Gaming & UI",
            ["CatCleanup"] = "Cleanup",

            // Tweaks
            ["TwExtTitle"] = "Show file extensions",
            ["TwExtDesc"] = "Displays .exe, .txt, .png and other extensions in Explorer",
            ["TwThisPcTitle"] = "Open \"This PC\" instead of \"Home\"",
            ["TwThisPcDesc"] = "Changes the default startup page in File Explorer",
            ["TwShortcutTitle"] = "Remove \"-Shortcut\" suffix",
            ["TwShortcutDesc"] = "New shortcuts will be created with clean names",
            ["TwDupDrivesTitle"] = "Fix duplicate drives in Explorer",
            ["TwDupDrivesDesc"] = "Removes duplicate removable drives in the navigation pane",
            ["TwWinUpdateTitle"] = "Pause Windows Update service",
            ["TwWinUpdateDesc"] = "Stops wuauserv service and disables automatic updates",
            ["TwTaskbarTitle"] = "Hide \"Task View\" and \"Widgets\"",
            ["TwTaskbarDesc"] = "Removes extra icons from the Windows 11 taskbar",
            ["TwStickyTitle"] = "Disable Sticky Keys",
            ["TwStickyDesc"] = "Disables the popup when pressing Shift 5 times",
            ["TwBingTitle"] = "Disable Bing web search",
            ["TwBingDesc"] = "Start menu search will only show local files",
            ["TwStartAdsTitle"] = "Remove Start menu and taskbar ads",
            ["TwStartAdsDesc"] = "Disables tips, app suggestions, and promotional blocks",
            ["TwChkdskTitle"] = "Set Chkdsk timeout to 1 minute",
            ["TwChkdskDesc"] = "Wait time before disk check on boot (60 seconds)",
            ["TwClipTitle"] = "Enable Clipboard History",
            ["TwClipDesc"] = "Turns on clipboard history (press Win + V)",
            // [AppLanguage.En]
            // UWP Apps
            ["UwpDescFormat"] = "Package: {0} (toggle DEL to uninstall)",
            ["UwpBingNews"] = "Bing News",
            ["UwpBingWeather"] = "Bing Weather",
            ["UwpCortana"] = "Cortana",
            ["UwpClipchamp"] = "Clipchamp (Video Editor)",
            ["UwpGetHelp"] = "Get Help (Support)",
            ["UwpTips"] = "Microsoft Tips",
            ["UwpSolitaire"] = "Solitaire Collection",
            ["UwpFeedback"] = "Feedback Hub",
            ["UwpXbox"] = "Xbox App",
            ["UwpYourPhone"] = "Your Phone (Phone Link)",

            // System
            ["TwTelemetryTitle"] = "Disable Windows Telemetry",
            ["TwTelemetryDesc"] = "Stops DiagTrack service and data collection",
            ["TwIndexingTitle"] = "Disable Search Indexing",
            ["TwIndexingDesc"] = "Reduces constant load on SSD/HDD",
            ["TwHighPerfTitle"] = "High Performance Power Plan",
            ["TwHighPerfDesc"] = "Activates the hidden Ultimate/High Performance scheme",

            // Gaming & UI
            ["TwGameBarTitle"] = "Disable Xbox Game Bar",
            ["TwGameBarDesc"] = "Removes background overlay to save RAM",
            ["TwTransparencyTitle"] = "Disable Window Transparency",
            ["TwTransparencyDesc"] = "Speeds up Windows UI responsiveness",
            ["TwMenuDelayTitle"] = "Reduce Menu Delay",
            ["TwMenuDelayDesc"] = "Sets MenuShowDelay to 0 ms in the registry",

            // Cleanup
            ["TwCleanTempTitle"] = "Clean %TEMP% Folder",
            ["TwCleanTempDesc"] = "Removes temporary system files",
            ["TwCleanUpdateTitle"] = "Clean Windows Update Cache",
            ["TwCleanUpdateDesc"] = "Frees up disk space in SoftwareDistribution"
        }
    };
}