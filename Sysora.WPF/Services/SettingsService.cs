using System.IO;
using System.Text.Json;

namespace Sysora.WPF.Services;

/// <summary>
/// مدل نگهداری تنظیمات پایدار برنامه در فایل محلی
/// </summary>
public sealed class AppSettings
{
    /// <summary>
    /// کد زبان انتخاب‌شده توسط کاربر ("en" یا "fa")
    /// </summary>
    public string Language { get; set; } = "en";
}

/// <summary>
/// مدیریت ذخیره و بازیابی تنظیمات برنامه به صورت خودکار روی دیسک
/// </summary>
public static class SettingsService
{
    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Sysora");

    private static readonly string SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private static AppSettings? _cachedSettings;

    /// <summary>
    /// دریافت تنظیمات فعلی برنامه (در اولین فراخوانی از فایل خوانده می‌شود)
    /// </summary>
    public static AppSettings Current => _cachedSettings ??= Load();

    /// <summary>
    /// خواندن تنظیمات از فایل JSON؛ در صورت نبود فایل، مقدار پیش‌فرض برگردانده می‌شود
    /// </summary>
    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
                return new AppSettings();

            string json = File.ReadAllText(SettingsFilePath);
            AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(json, SerializerOptions);
            return loaded ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    /// <summary>
    /// ذخیره تنظیمات فعلی در فایل JSON
    /// </summary>
    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            string json = JsonSerializer.Serialize(Current, SerializerOptions);
            File.WriteAllText(SettingsFilePath, json);
        }
        catch
        {
            // جلوگیری از توقف برنامه در صورت محدودیت دسترسی نوشتن
        }
    }
}