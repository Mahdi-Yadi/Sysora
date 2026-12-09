using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Sysora.WPF.Core;
using Sysora.WPF.Services;

namespace Sysora.WPF.views;

/// <summary>
/// پنجره اصلی برنامه بهینه‌سازی Sysora با پشتیبانی از دو زبان فارسی و انگلیسی
/// </summary>
public partial class MainWindow : Window
{
    private readonly List<Tweak> _tweaks = Catalog.Tweaks();
    private readonly List<Tweak> _startupItems = Catalog.StartupItems();

    private string _lastStatusKey = "Status_Ready";
    private object[] _lastStatusArgs = Array.Empty<object>();
    private long _lastCleanTotalBytes;

    public MainWindow()
    {
        InitializeComponent();

        _tweaks.ForEach(t => { t.Refresh(); t.PropertyChanged += (_, _) => RefreshStats(); });
        _startupItems.ForEach(t => t.Refresh());

        LocalizationService.LanguageChanged += OnLanguageChanged;

        BindLists();
        RefreshStats();
        UpdateStatus();
        _ = ScanAsync();
    }

    /// <summary>
    /// اتصال لیست‌های بهینه‌سازی و استارتاپ به رابط کاربری همراه با گروه‌بندی
    /// </summary>
    private void BindLists()
    {
        TweakList.ItemsSource = Grouped(_tweaks, OptimizeSearch?.Text);
        StartupList.ItemsSource = Grouped(_startupItems, StartupSearch?.Text);
    }

    /// <summary>
    /// گروه‌بندی آیتم‌ها بر اساس دسته‌بندی ترجمه‌شده و اعمال فیلتر جست‌وجو
    /// </summary>
    private static ICollectionView Grouped(List<Tweak> list, string? filter = null)
    {
        List<LocalizedTweakWrapper> wrapped = list
            .Select(t => new LocalizedTweakWrapper(t))
            .ToList();

        ListCollectionView view = new ListCollectionView(wrapped);
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(LocalizedTweakWrapper.LocalizedCategory)));

        if (!string.IsNullOrWhiteSpace(filter))
        {
            string query = filter.Trim();
            view.Filter = obj => obj is LocalizedTweakWrapper item &&
                (item.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 item.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 item.LocalizedCategory.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        return view;
    }

    /// <summary>
    /// به‌روزرسانی متون پویا پس از تغییر زبان برنامه
    /// </summary>
    private void OnLanguageChanged()
    {
        BindLists();
        UpdateStatus();
        CleanTotal.Text = LocalizationService.Format("Cleaner_TotalFormat", Cleaner.Fmt(_lastCleanTotalBytes));
        _ = RefreshCleanerLabelsAsync();
    }

    /// <summary>
    /// تنظیم پیام نوار وضعیت بر اساس کلید منبع زبان
    /// </summary>
    private void SetStatus(string resourceKey, params object[] args)
    {
        _lastStatusKey = string.IsNullOrWhiteSpace(resourceKey) ? "Status_Ready" : resourceKey;
        _lastStatusArgs = args;
        UpdateStatus();
    }

    private void UpdateStatus() =>
        StatusText.Text = _lastStatusArgs.Length > 0
            ? LocalizationService.Format(_lastStatusKey, _lastStatusArgs)
            : LocalizationService.Get(_lastStatusKey);

    // ---- کنترل پنجره، تغییر زبان و ناوبری ----
    private void LangSwitch_Click(object s, RoutedEventArgs e) =>
        LocalizationService.ToggleLanguage();

    private void Drag(object s, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2 && e.ChangedButton == MouseButton.Left)
        {
            Max_Click(s, e);
            return;
        }

        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    private void Min_Click(object s, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Max_Click(object s, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
            WindowShell.CornerRadius = new CornerRadius(14);
            MaxIcon.Text = "\uE922";
        }
        else
        {
            WindowState = WindowState.Maximized;
            WindowShell.CornerRadius = new CornerRadius(0);
            MaxIcon.Text = "\uE923";
        }
    }

    private void Close_Click(object s, RoutedEventArgs e) => Close();

    private void Nav_Checked(object s, RoutedEventArgs e)
    {
        if (PageHost is null) return;
        string tag = (string)((RadioButton)s).Tag;
        foreach (FrameworkElement p in PageHost.Children)
            p.Visibility = p.Name == "Page" + tag ? Visibility.Visible : Visibility.Collapsed;
    }

    // ---- فیلترهای جست‌وجو ----
    private void OptimizeSearch_TextChanged(object s, TextChangedEventArgs e) =>
        TweakList.ItemsSource = Grouped(_tweaks, OptimizeSearch.Text);

    private void StartupSearch_TextChanged(object s, TextChangedEventArgs e) =>
        StartupList.ItemsSource = Grouped(_startupItems, StartupSearch.Text);

    // ---- نمای کلی ----
    private void RefreshStats()
    {
        (double used, double total, _) = Native.Ram();
        RamText.Text = $"{used:0.0} / {total:0.0} GB";
        RamBar.Value = total > 0 ? Math.Clamp((used / total) * 100.0, 0, 100) : 0;

        DriveInfo d = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
        double freeGb = d.AvailableFreeSpace / 1073741824d;
        double totalGb = d.TotalSize / 1073741824d;
        DiskText.Text = $"{freeGb:0} GB";
        DiskBar.Value = totalGb > 0 ? Math.Clamp((freeGb / totalGb) * 100.0, 0, 100) : 0;

        int appliedCount = _tweaks.Count(t => t.Enabled);
        AppliedText.Text = $"{appliedCount} / {_tweaks.Count}";
        AppliedBar.Value = _tweaks.Count > 0 ? (appliedCount * 100.0) / _tweaks.Count : 0;
    }

    private async void Restore_Click(object s, RoutedEventArgs e)
    {
        SetStatus("Status_CreatingRestore");
        bool ok = await Task.Run(() => Catalog.Run("powershell",
            "-NoProfile -Command \"Checkpoint-Computer -Description 'Sysora' -RestorePointType MODIFY_SETTINGS\"") == 0);
        SetStatus(ok ? "Status_RestoreCreated" : "Status_RestoreFailed");
    }

    private void ApplySafe_Click(object s, RoutedEventArgs e)
    {
        foreach (Tweak t in _tweaks.Where(t => t.Risk == Risk.Safe))
            t.Enabled = true;
        SetStatus("Status_SafeApplied");
    }

    private void RevertAll_Click(object s, RoutedEventArgs e)
    {
        foreach (Tweak t in _tweaks)
            t.Enabled = false;
        SetStatus("Status_RevertedAll");
    }

    // ---- پاک‌سازی ----
    private async Task ScanAsync()
    {
        SetStatus("Status_Scanning");
        long[] sizes = await Task.Run(() => Cleaner.Targets.Select(Cleaner.Size).ToArray());
        _lastCleanTotalBytes = sizes.Sum();

        CleanList.ItemsSource = Cleaner.Targets
            .Select((t, i) => new Row(LocalizationService.TranslateItemName(t.Name), Cleaner.Fmt(sizes[i])))
            .ToList();

        CleanTotal.Text = LocalizationService.Format("Cleaner_TotalFormat", Cleaner.Fmt(_lastCleanTotalBytes));
        SetStatus("Status_Ready");
    }

    private async Task RefreshCleanerLabelsAsync()
    {
        long[] sizes = await Task.Run(() => Cleaner.Targets.Select(Cleaner.Size).ToArray());
        CleanList.ItemsSource = Cleaner.Targets
            .Select((t, i) => new Row(LocalizationService.TranslateItemName(t.Name), Cleaner.Fmt(sizes[i])))
            .ToList();
    }

    private async void Rescan_Click(object s, RoutedEventArgs e) => await ScanAsync();

    private async void Clean_Click(object s, RoutedEventArgs e)
    {
        SetStatus("Status_Cleaning");
        long freed = await Task.Run(() => Cleaner.Targets.Sum(t => Cleaner.Clean(t)));
        await ScanAsync();
        SetStatus("Status_FreedFormat", Cleaner.Fmt(freed));
    }

    private async void Recycle_Click(object s, RoutedEventArgs e)
    {
        await Task.Run(Native.EmptyRecycleBin);
        SetStatus("Status_RecycleEmptied");
    }

    /// <summary>
    /// کلاس پوششی برای نمایش دسته‌بندی ترجمه‌شده و حفظ بایندینگ دوطرفه Enabled روی مدل اصلی Tweak
    /// </summary>
    private sealed class LocalizedTweakWrapper : INotifyPropertyChanged
    {
        private readonly Tweak _inner;

        public LocalizedTweakWrapper(Tweak inner)
        {
            _inner = inner;
            _inner.PropertyChanged += (_, e) => PropertyChanged?.Invoke(this, e);
        }

        public string Title => LocalizationService.TranslateItemName(_inner.Title);
        public string Description => LocalizationService.TranslateItemName(_inner.Description);
        public string LocalizedCategory => LocalizationService.TranslateItemName(_inner.Category);
        public Risk Risk => _inner.Risk;

        public bool Enabled
        {
            get => _inner.Enabled;
            set => _inner.Enabled = value;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}