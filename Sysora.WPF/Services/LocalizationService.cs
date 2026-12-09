using System.Windows;

namespace Sysora.WPF.Services;

/// <summary>
/// مدیریت تغییر زبان رابط کاربری (فارسی و انگلیسی)، جهت چیدمان و ترجمه دقیق عنوان و توضیحات بهینه‌سازی‌ها
/// </summary>
public static class LocalizationService
{
    private const string EnglishDictPath = "Localization/Strings.en.xaml";
    private const string PersianDictPath = "Localization/Strings.fa.xaml";

    /// <summary>
    /// رویدادی که پس از تغییر زبان برنامه برای به‌روزرسانی لیست‌ها و متون پویا فراخوانی می‌شود
    /// </summary>
    public static event Action? LanguageChanged;

    /// <summary>
    /// کد زبان فعال فعلی ("en" یا "fa")
    /// </summary>
    public static string CurrentLanguage { get; private set; } = "en";

    /// <summary>
    /// مشخص می‌کند که آیا زبان فعلی برنامه فارسی (راست‌به‌چپ) است یا خیر
    /// </summary>
    public static bool IsPersian => CurrentLanguage == "fa";

    /// <summary>
    /// نگاشت کامل و دقیق تمامی دسته‌بندی‌ها، بهینه‌سازی‌های Catalog و اهداف پاک‌سازی Cleaner به فارسی
    /// </summary>
    private static readonly Dictionary<string, string> PersianCatalogMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // ==================== دسته‌بندی‌های بهینه‌سازی و استارتاپ (Catalog Categories) ====================
        ["Performance"] = "کارایی و سرعت",
        ["Privacy"] = "حریم خصوصی",
        ["Usability"] = "سهولت استفاده",
        ["Current user"] = "کاربر فعلی",
        ["All users"] = "همه کاربران",

        // ==================== بخش کارایی و سرعت (Performance Tweaks) ====================
        ["Faster menus"] = "باز شدن سریع‌تر منوها",
        ["Shortens the delay before menus open (400 ms to 100 ms)."] = "تاخیر پیش از باز شدن منوها را کاهش می‌دهد (از ۴۰۰ به ۱۰۰ میلی‌ثانیه).",

        ["No startup app delay"] = "حذف تاخیر اجرای برنامه‌های آغازین",
        ["Desktop apps launch right after login instead of waiting ~10 s."] = "برنامه‌های دسکتاپ بلافاصله پس از ورود به سیستم و بدون حدود ۱۰ ثانیه انتظار اجرا می‌شوند.",

        ["Disable Game DVR recording"] = "غیرفعال‌سازی ضبط پس‌زمینه بازی (Game DVR)",
        ["Stops background capture that costs frames and RAM in games."] = "ضبط تصویر در پس‌زمینه را که باعث افت فریم و مصرف حافظه رم در بازی‌ها می‌شود متوقف می‌کند.",

        ["Stop background apps"] = "توقف برنامه‌های پس‌زمینه",
        ["Prevents Store apps from running when you are not using them."] = "از اجرای برنامه‌های فروشگاه ویندوز در زمانی که از آن‌ها استفاده نمی‌کنید جلوگیری می‌کند.",

        ["Disable transparency effects"] = "غیرفعال‌سازی جلوه‌های شفافیت",
        ["Saves GPU and memory, especially on low-end hardware."] = "مصرف پردازنده گرافیکی و حافظه را کاهش می‌دهد؛ به‌ویژه در سخت‌افزارهای ضعیف‌تر موثر است.",

        ["Faster shutdown"] = "خاموش شدن سریع‌تر ویندوز",
        ["Waits 2 s instead of 5 s for services to stop at shutdown."] = "هنگام خاموش کردن سیستم، به‌جای ۵ ثانیه تنها ۲ ثانیه برای توقف سرویس‌ها صبر می‌کند.",

        ["Disable hibernation"] = "غیرفعال‌سازی حالت Hibernate",
        ["Deletes hiberfil.sys and frees several GB. Also disables Fast Startup."] = "فایل hiberfil.sys را حذف کرده و چندین گیگابایت فضا آزاد می‌کند. قابلیت Fast Startup را نیز غیرفعال می‌کند.",

        // ==================== بخش حریم خصوصی (Privacy Tweaks) ====================
        ["Disable advertising ID"] = "غیرفعال‌سازی شناسه تبلیغاتی",
        ["Apps can no longer use a per-user ID to profile you."] = "برنامه‌ها دیگر نمی‌توانند از شناسه اختصاصی کاربر برای تحلیل رفتار و نمایش تبلیغات استفاده کنند.",

        ["Minimize telemetry"] = "حداقل‌سازی تله‌متری و گزارش‌دهی",
        ["Sets diagnostic data to the lowest level your edition allows."] = "ارسال داده‌های تشخیصی و آماری ویندوز را روی پایین‌ترین سطح مجاز نسخه سیستم‌عامل قرار می‌دهد.",

        ["Disable activity history"] = "غیرفعال‌سازی تاریخچه فعالیت‌ها",
        ["Stops Windows from collecting your app and file activity timeline."] = "جمع‌آوری جدول زمانی فعالیت‌های شما در برنامه‌ها و فایل‌ها توسط ویندوز را متوقف می‌کند.",

        ["Disable Windows tips and suggestions"] = "غیرفعال‌سازی نکات و پیشنهادهای ویندوز",
        ["Removes promoted apps and suggestions from Start and Settings."] = "برنامه‌های تبلیغاتی و پیشنهادها را از منوی استارت و بخش تنظیمات حذف می‌کند.",

        ["Disable Bing in Start search"] = "غیرفعال‌سازی جست‌وجوی بینگ در منوی استارت",
        ["Keeps Start search local, faster and more private."] = "جست‌وجوی منوی استارت را به فایل‌های محلی محدود می‌کند تا سریع‌تر و خصوصی‌تر باشد.",

        ["Disable error reporting"] = "غیرفعال‌سازی گزارش‌دهی خطاها",
        ["Stops crash reports from being sent to Microsoft."] = "از ارسال گزارش‌های کرش و خطای برنامه‌ها به مایکروسافت جلوگیری می‌کند.",

        ["Download updates from Microsoft only"] = "دریافت به‌روزرسانی‌ها فقط از سرورهای مایکروسافت",
        ["Disables peer-to-peer update sharing and saves bandwidth."] = "اشتراک‌گذاری همتابه‌همتای (P2P) فایل‌های آپدیت را غیرفعال کرده و در پهنای باند صرفه‌جویی می‌کند.",

        // ==================== بخش سهولت استفاده (Usability Tweaks) ====================
        ["Show file extensions"] = "نمایش پسوند فایل‌ها",
        ["Always show .exe, .pdf and so on. This is safer against disguised files."] = "پسوندهایی مانند ‎.exe و ‎.pdf را همیشه نمایش می‌دهد که امنیت بیشتری در برابر فایل‌های جعلی ایجاد می‌کند.",

        ["Open Explorer to This PC"] = "باز کردن فایل اکسپلورر در بخش This PC",
        ["Skips Quick access when opening File Explorer."] = "هنگام باز کردن فایل اکسپلورر، بخش Quick access را رد کرده و مستقیماً وارد This PC می‌شود.",

        // ==================== اهداف پاک‌سازی (Cleaner Targets) ====================
        ["User temp files"] = "فایل‌های موقت کاربر",
        ["Windows temp"] = "فایل‌های موقت ویندوز",
        ["Crash dumps"] = "گزارش‌های کرش سیستم (Crash Dumps)",
        ["Thumbnail cache"] = "حافظه نهان تصاویر بندانگشتی",
        ["Windows error reports"] = "گزارش‌های خطای ویندوز (WER)"
    };

    /// <summary>
    /// بازیابی و اعمال زبان ذخیره‌شده هنگام شروع به کار برنامه
    /// </summary>
    public static void Initialize()
    {
        string savedLanguage = SettingsService.Current.Language;
        SetLanguage(savedLanguage, persist: false);
    }

    /// <summary>
    /// تغییر زبان برنامه بین فارسی و انگلیسی و ذخیره اختیاری آن در تنظیمات
    /// </summary>
    public static void SetLanguage(string langCode, bool persist = true)
    {
        string normalized = langCode.Equals("fa", StringComparison.OrdinalIgnoreCase) ? "fa" : "en";
        string targetUri = normalized == "fa" ? PersianDictPath : EnglishDictPath;

        ResourceDictionary newDict = new ResourceDictionary
        {
            Source = new Uri(targetUri, UriKind.Relative)
        };

        ResourceDictionary appResources = Application.Current.Resources;
        ResourceDictionary? existingLangDict = appResources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null &&
                                 (d.Source.OriginalString.EndsWith("Strings.en.xaml", StringComparison.OrdinalIgnoreCase) ||
                                  d.Source.OriginalString.EndsWith("Strings.fa.xaml", StringComparison.OrdinalIgnoreCase)));

        if (existingLangDict != null)
        {
            int index = appResources.MergedDictionaries.IndexOf(existingLangDict);
            appResources.MergedDictionaries[index] = newDict;
        }
        else
        {
            appResources.MergedDictionaries.Add(newDict);
        }

        CurrentLanguage = normalized;

        if (persist)
        {
            SettingsService.Current.Language = normalized;
            SettingsService.Save();
        }

        LanguageChanged?.Invoke();
    }

    /// <summary>
    /// جابه‌جایی سریع بین فارسی و انگلیسی همراه با ذخیره خودکار
    /// </summary>
    public static void ToggleLanguage() => SetLanguage(IsPersian ? "en" : "fa", persist: true);

    /// <summary>
    /// دریافت رشته ترجمه‌شده بر اساس کلید از منابع فعال
    /// </summary>
    public static string Get(string key)
    {
        if (Application.Current.TryFindResource(key) is string value)
            return value;

        return key;
    }

    /// <summary>
    /// دریافت رشته ترجمه‌شده به همراه جایگذاری پارامترها
    /// </summary>
    public static string Format(string key, params object[] args) =>
        string.Format(Get(key), args);

    /// <summary>
    /// ترجمه عنوان، توضیحات، نام دسته‌بندی یا هدف پاک‌سازی در حالت فارسی
    /// </summary>
    public static string TranslateItemName(string originalText)
    {
        if (!IsPersian || string.IsNullOrWhiteSpace(originalText))
            return originalText;

        string trimmed = originalText.Trim();
        if (PersianCatalogMap.TryGetValue(trimmed, out string? exactMatch))
            return exactMatch;

        string withoutTrailingDot = trimmed.TrimEnd('.');
        if (PersianCatalogMap.TryGetValue(withoutTrailingDot, out string? normalizedMatch))
            return normalizedMatch;

        return originalText;
    }
}