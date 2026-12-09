using System.ComponentModel;
namespace Sysora.WPF.Core;

public enum Risk { Safe, Careful }

public sealed class Tweak : INotifyPropertyChanged
{
    public string Category { get; init; } = "";
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public Risk Risk { get; init; }
    public Func<bool> IsOn { get; init; } = () => false;
    public Action<bool> Set { get; init; } = _ => { };

    bool _on;
    public bool Enabled
    {
        get => _on;
        set
        {
            if (_on == value) return;
            try { Set(value); _on = value; } catch { /* keep previous state */ }
            PropertyChanged?.Invoke(this, new(nameof(Enabled)));
        }
    }

    public void Refresh() { _on = IsOn(); PropertyChanged?.Invoke(this, new(nameof(Enabled))); }
    public event PropertyChangedEventHandler? PropertyChanged;
}
