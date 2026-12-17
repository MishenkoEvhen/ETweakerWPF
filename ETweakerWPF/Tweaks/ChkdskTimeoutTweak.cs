using System.Diagnostics;
using Microsoft.Win32;
using ETweakerWPF.Core;
using ETweakerWPF.Services;

namespace ETweakerWPF.Tweaks;

public sealed class ChkdskTimeoutTweak : TweakBase
{
    public ChkdskTimeoutTweak()
        : base(
            LocalizationService.Instance.Get("TwChkdskTitle"),
            LocalizationService.Instance.Get("TwChkdskDesc"))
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
            using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager");
            IsEnabled = key?.GetValue("AutoChkTimeout") is int val && val == 60;
        }
        catch
        {
            IsEnabled = false;
        }
    }

    public override void Apply()
    {
        if (!OperatingSystem.IsWindows()) return;

        int seconds = IsEnabled ? 60 : 8;
        RunChkntfs($"/t:{seconds}");
    }

    private static void RunChkntfs(string args)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "chkntfs.exe",
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            });
            process?.WaitForExit(5000);
        }
        catch
        {
            // Игнорируем ошибки запуска chkntfs
        }
    }
}