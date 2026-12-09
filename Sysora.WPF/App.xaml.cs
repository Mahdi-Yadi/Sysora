using Sysora.WPF.Services;
using System.Windows;
namespace Sysora.WPF;
/// <summary>
/// نقطه ورود برنامه WPF و بارگذاری تنظیمات اولیه پیش از نمایش رابط کاربری
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        LocalizationService.Initialize();
    }
}