using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

internal static class WindowsInput
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Device
    {
        public ushort Page, Usage;
        public uint Flags;
        public IntPtr Target;
    }
    [StructLayout(LayoutKind.Sequential)]
    internal struct ScreenPoint { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    private static bool bossHotkeyHeld;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterRawInputDevices([In] Device[] devices, uint count, uint size);
    [DllImport("user32.dll")]
    private static extern uint GetRawInputData(IntPtr message, uint command, IntPtr buffer, ref uint size, uint headerSize);
    [DllImport("user32.dll")] internal static extern bool GetCursorPos(out ScreenPoint pt);
    [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] internal static extern int GetWindowLong(IntPtr hwnd, int index);
    [DllImport("user32.dll")] internal static extern int SetWindowLong(IntPtr hwnd, int index, int value);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern IntPtr GetShellWindow();
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassNameW(IntPtr hwnd, StringBuilder buf, int max);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfoW(IntPtr mon, ref MONITORINFO mi);

    public static void Listen(IntPtr hwnd, bool enable)
    {
        Device keyboard = new Device
        {
            Page = 1,
            Usage = 6,
            Flags = enable ? 0x100u : 1u,
            Target = enable ? hwnd : IntPtr.Zero
        };
        Device mouse = keyboard;
        mouse.Usage = 2;
        if (!RegisterRawInputDevices(new Device[] { keyboard, mouse }, 2, (uint)Marshal.SizeOf(typeof(Device))))
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    private static uint ReadPacket(IntPtr message, IntPtr buffer)
    {
        uint size = 128;
        return GetRawInputData(message, 0x10000003, buffer, ref size, (uint)(8 + 2 * IntPtr.Size));
    }

    // Detects Ctrl+Alt+H via RawInput so the boss key works even when hidden or over fullscreen apps.
    public static bool CheckBossHotkey(IntPtr message, IntPtr buffer)
    {
        uint read = ReadPacket(message, buffer);
        int header = 8 + 2 * IntPtr.Size;
        if (read == uint.MaxValue || read < header + 16 || Marshal.ReadInt32(buffer) != 1) return false;
        int scan = (ushort)Marshal.ReadInt16(buffer, header);
        int flags = (ushort)Marshal.ReadInt16(buffer, header + 2);
        int key = (ushort)Marshal.ReadInt16(buffer, header + 6);
        if (scan == 255) return false;
        bool isBreak = (flags & 1) != 0;
        if (key == 0x48)
        {
            if (isBreak) { bossHotkeyHeld = false; return false; }
            if (bossHotkeyHeld) return false;
            bool ctrl = GetAsyncKeyState(0x11) < 0;
            bool alt = GetAsyncKeyState(0x12) < 0;
            if (ctrl && alt)
            {
                bossHotkeyHeld = true;
                return true;
            }
            return false;
        }
        if (isBreak && (key == 0x11 || key == 0xA2 || key == 0xA3 || key == 0x12 || key == 0xA4 || key == 0xA5))
            bossHotkeyHeld = false;
        return false;
    }

    public static bool IsOtherAppFullscreen(IntPtr selfHwnd)
    {
        IntPtr fg = GetForegroundWindow();
        if (fg == IntPtr.Zero || fg == selfHwnd || fg == GetShellWindow()) return false;
        if (!IsWindowVisible(fg) || IsIconic(fg)) return false;
        var cls = new StringBuilder(64);
        if (GetClassNameW(fg, cls, cls.Capacity) > 0)
        {
            string name = cls.ToString();
            if (name == "Progman" || name == "WorkerW" || name == "Shell_TrayWnd" || name == "Shell_SecondaryTrayWnd")
                return false;
        }
        RECT winRect;
        if (!GetWindowRect(fg, out winRect)) return false;
        IntPtr mon = MonitorFromWindow(fg, 2);
        if (mon == IntPtr.Zero) return false;
        var mi = new MONITORINFO { cbSize = Marshal.SizeOf(typeof(MONITORINFO)) };
        if (!GetMonitorInfoW(mon, ref mi)) return false;
        return winRect.Left <= mi.rcMonitor.Left && winRect.Top <= mi.rcMonitor.Top
            && winRect.Right >= mi.rcMonitor.Right && winRect.Bottom >= mi.rcMonitor.Bottom;
    }

    public static void Process(IntPtr message, IntPtr buffer, CatScene scene, double now)
    {
        ProcessPacket(buffer, ReadPacket(message, buffer), scene, now);
    }

    internal static void ProcessPacket(IntPtr buffer, uint read, CatScene scene, double now)
    {
        int header = 8 + 2 * IntPtr.Size;
        if (read == uint.MaxValue || read < header) return;
        int type = Marshal.ReadInt32(buffer);
        if (type == 0 && read >= header + 24)
        {
            // RAWMOUSE's aligned button union begins four bytes into its payload.
            int buttons = (ushort)Marshal.ReadInt16(buffer, header + 4);
            if ((buttons & 1) != 0) scene.MouseButton(1, true, now);
            if ((buttons & 2) != 0) scene.MouseButton(1, false, now);
            if ((buttons & 4) != 0) scene.MouseButton(2, true, now);
            if ((buttons & 8) != 0) scene.MouseButton(2, false, now);
            return;
        }
        if (type != 1 || read < header + 16) return;
        int scan = (ushort)Marshal.ReadInt16(buffer, header);
        int flags = (ushort)Marshal.ReadInt16(buffer, header + 2);
        int key = (ushort)Marshal.ReadInt16(buffer, header + 6);
        if ((flags & 1) != 0 || scan == 255 || key < 1 || key > 254) return;
        if (key == 16) key = scan == 0x36 ? 161 : 160;
        else if (key == 17) key = (flags & 2) != 0 ? 163 : 162;
        else if (key == 18) key = (flags & 2) != 0 ? 165 : 164;
        scene.Strike(key, now);
    }
}
