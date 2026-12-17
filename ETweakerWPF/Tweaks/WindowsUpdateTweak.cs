using System.Diagnostics;
using Microsoft.Win32;
using ETweakerWPF.Core;
using ETweakerWPF.Services;

namespace ETweakerWPF.Tweaks;

public sealed class WindowsUpdateTweak : TweakBase
{
    public WindowsUpdateTweak()
        : base(
            LocalizationService.Instance.Get("TwWinUpdateTitle"),
            LocalizationService.Instance.Get("TwWinUpdateDesc"))
    {
        RefreshState();
    }

    public override void RefreshState()
    {
        if (!OperatingSystem.IsWindows())
        {
            IsEnabled = false;
            return;
        }

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\wuauserv");
            IsEnabled = key?.GetValue("Start") is int start && start == 4;
        }
        catch
        {
            IsEnabled = false;
        }
    }

    public override void Apply()
    {
        if (!OperatingSystem.IsWindows()) return;

        if (IsEnabled)
        {
            RunSc("stop wuauserv");
            RunSc("config wuauserv start= disabled");
        }
        else
        {
            RunSc("config wuauserv start= demand");
            RunSc("start wuauserv");
        }
    }

    private static void RunSc(string args)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "sc.exe",
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            });
            process?.WaitForExit(5000);
        }
        catch
        {
            // Игнорируем ошибки запуска sc
        }
    }
}