using System.Runtime.InteropServices;
namespace Sysora.WPF.Core;

public static class Native
{
    [StructLayout(LayoutKind.Sequential)]
    struct MemStatus
    {
        public uint Length, Load;
        public ulong TotalPhys, AvailPhys, TotalPage, AvailPage, TotalVirt, AvailVirt, AvailExt;
    }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MemStatus m);
    [DllImport("shell32.dll")] static extern int SHEmptyRecycleBin(IntPtr hwnd, string? root, uint flags);

    public static (double usedGb, double totalGb, uint load) Ram()
    {
        var m = new MemStatus { Length = (uint)Marshal.SizeOf<MemStatus>() };
        GlobalMemoryStatusEx(ref m);
        const double G = 1024d * 1024 * 1024;
        return ((m.TotalPhys - m.AvailPhys) / G, m.TotalPhys / G, m.Load);
    }

    public static void EmptyRecycleBin() => SHEmptyRecycleBin(IntPtr.Zero, null, 7); // no confirm/progress/sound
}
