using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
namespace Sysora.WPF.Core;

public static class Catalog
{
    static readonly RegistryKey U = Registry.CurrentUser, M = Registry.LocalMachine;
    const string Adv = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
    const string Cdm = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Approved = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    public static int Run(string exe, string args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo(exe, args) { CreateNoWindow = true, UseShellExecute = false });
            p!.WaitForExit(30000);
            return p.ExitCode;
        }
        catch { return -1; }
    }

    // "on" = the optimized value. "off" = the Windows default (null => delete the value to restore default).
    static Tweak R(string cat, string title, string desc, Risk risk, RegistryKey hive, string path, string name,
                   object on, object? off, RegistryValueKind kind = RegistryValueKind.DWord) => new()
    {
        Category = cat, Title = title, Description = desc, Risk = risk,
        IsOn = () => { using var k = hive.OpenSubKey(path); return Equals(k?.GetValue(name), on); },
        Set = v =>
        {
            using var k = hive.CreateSubKey(path, true);
            if (v) k.SetValue(name, on, kind);
            else if (off is null) k.DeleteValue(name, false);
            else k.SetValue(name, off, kind);
        }
    };

    public static List<Tweak> Tweaks() => new()
    {
        // Performance
        R("Performance", "Faster menus", "Shortens the delay before menus open (400 ms to 100 ms).", Risk.Safe,
          U, @"Control Panel\Desktop", "MenuShowDelay", "100", "400", RegistryValueKind.String),
        R("Performance", "No startup app delay", "Desktop apps launch right after login instead of waiting ~10 s.", Risk.Safe,
          U, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", 0, null),
        R("Performance", "Disable Game DVR recording", "Stops background capture that costs frames and RAM in games.", Risk.Safe,
          U, @"System\GameConfigStore", "GameDVR_Enabled", 0, 1),
        R("Performance", "Stop background apps", "Prevents Store apps from running when you are not using them.", Risk.Safe,
          U, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, 0),
        R("Performance", "Disable transparency effects", "Saves GPU and memory, especially on low-end hardware.", Risk.Safe,
          U, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0, 1),
        R("Performance", "Faster shutdown", "Waits 2 s instead of 5 s for services to stop at shutdown.", Risk.Careful,
          M, @"SYSTEM\CurrentControlSet\Control", "WaitToKillServiceTimeout", "2000", "5000", RegistryValueKind.String),
        new Tweak
        {
            Category = "Performance", Title = "Disable hibernation", Risk = Risk.Careful,
            Description = "Deletes hiberfil.sys and frees several GB. Also disables Fast Startup.",
            IsOn = () => !File.Exists(Environment.ExpandEnvironmentVariables(@"%SystemDrive%\hiberfil.sys")),
            Set = v => Run("powercfg", v ? "/h off" : "/h on")
        },

        // Privacy
        R("Privacy", "Disable advertising ID", "Apps can no longer use a per-user ID to profile you.", Risk.Safe,
          U, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0, 1),
        R("Privacy", "Minimize telemetry", "Sets diagnostic data to the lowest level your edition allows.", Risk.Safe,
          M, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, null),
        R("Privacy", "Disable activity history", "Stops Windows from collecting your app and file activity timeline.", Risk.Safe,
          M, @"SOFTWARE\Policies\Microsoft\Windows\System", "PublishUserActivities", 0, null),
        R("Privacy", "Disable Windows tips and suggestions", "Removes promoted apps and suggestions from Start and Settings.", Risk.Safe,
          U, Cdm, "SubscribedContent-338389Enabled", 0, 1),
        R("Privacy", "Disable Bing in Start search", "Keeps Start search local, faster and more private.", Risk.Safe,
          U, @"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1, null),
        R("Privacy", "Disable error reporting", "Stops crash reports from being sent to Microsoft.", Risk.Safe,
          M, @"SOFTWARE\Microsoft\Windows\Windows Error Reporting", "Disabled", 1, 0),
        R("Privacy", "Download updates from Microsoft only", "Disables peer-to-peer update sharing and saves bandwidth.", Risk.Safe,
          M, @"SOFTWARE\Microsoft\Windows\CurrentVersion\DeliveryOptimization\Config", "DODownloadMode", 0, null),

        // Usability
        R("Usability", "Show file extensions", "Always show .exe, .pdf and so on. This is safer against disguised files.", Risk.Safe,
          U, Adv, "HideFileExt", 0, 1),
        R("Usability", "Open Explorer to This PC", "Skips Quick access when opening File Explorer.", Risk.Safe,
          U, Adv, "LaunchTo", 1, 2),
    };

    public static List<Tweak> StartupItems()
    {
        var list = new List<Tweak>();
        foreach (var (hive, label) in new[] { (U, "Current user"), (M, "All users") })
        {
            using var run = hive.OpenSubKey(RunKey);
            if (run is null) continue;
            foreach (var n in run.GetValueNames())
            {
                var name = n; var h = hive;
                var t = new Tweak
                {
                    Category = label, Title = name, Risk = Risk.Safe,
                    Description = run.GetValue(name)?.ToString() ?? "",
                    IsOn = () =>
                    {
                        using var a = h.OpenSubKey(Approved);
                        return !(a?.GetValue(name) is byte[] b && b.Length > 0 && (b[0] & 1) == 1);
                    },
                    Set = on =>
                    {
                        using var a = h.CreateSubKey(Approved, true);
                        var b = new byte[12]; b[0] = (byte)(on ? 2 : 3);
                        a.SetValue(name, b, RegistryValueKind.Binary);
                    }
                };
                t.Refresh();
                list.Add(t);
            }
        }
        return list;
    }
}
