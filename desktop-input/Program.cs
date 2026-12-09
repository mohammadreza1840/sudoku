using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Automation;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length != 2 || !int.TryParse(args[0], out var playerId)) return;
        using var instance = new Mutex(true, @"Local\SudokuMiddleClick-" + playerId, out var first);
        if (!first) return;
        Native.SetProcessDpiAwarenessContext(new IntPtr(-4));
        using var bridge = new MiddleClickWindow(playerId, args[1]);
        Application.Run();
    }
}

internal sealed class MiddleClickWindow : NativeWindow, IDisposable
{
    private readonly int playerId;
    private readonly string logPath;
    private readonly Process player;
    private readonly EventWaitHandle stopSignal;
    private readonly System.Windows.Forms.Timer lifetime = new() { Interval = 1000 };
    private IntPtr input;
    private IntPtr pressedInput;
    private Native.Point pressedPoint;

    internal MiddleClickWindow(int playerId, string logPath)
    {
        this.playerId = playerId;
        this.logPath = logPath;
        player = Process.GetProcessById(playerId);
        stopSignal = new EventWaitHandle(false, EventResetMode.ManualReset, @"Local\SudokuMiddleClick-Stop-" + playerId);
        CreateHandle(new CreateParams { Caption = "Sudoku middle mouse bridge", Parent = new IntPtr(-3) });
        var devices = new[] { new Native.RawInputDevice { UsagePage = 1, Usage = 2, Flags = 0x100, Target = Handle } };
        if (!Native.RegisterRawInputDevices(devices, 1, (uint)Marshal.SizeOf<Native.RawInputDevice>()))
            throw new System.ComponentModel.Win32Exception();
        FindInput();
        if (input == IntPtr.Zero) throw new InvalidOperationException("Sudoku WebView2 input window was not found.");
        Log($"Ready; player={playerId}; input={input}; middle clicks only; no autostart.");
        lifetime.Tick += (_, _) =>
        {
            if (player.HasExited || stopSignal.WaitOne(0)) { Log("Player exited or stop requested; bridge stopped."); Application.ExitThread(); }
        };
        lifetime.Start();
    }

    private void FindInput()
    {
        input = IntPtr.Zero;
        Native.EnumWindows((top, _) =>
        {
            Inspect(top);
            Native.EnumChildWindows(top, (child, _) => { Inspect(child); return true; }, IntPtr.Zero);
            return input == IntPtr.Zero;
        }, IntPtr.Zero);
    }

    private void Inspect(IntPtr window)
    {
        Native.GetWindowThreadProcessId(window, out var pid);
        if (pid != playerId) return;
        var host = Native.FindWindowEx(window, IntPtr.Zero, "Chrome_WidgetWin_0", null);
        if (host == IntPtr.Zero) return;
        var target = Native.FindWindowEx(host, IntPtr.Zero, "Chrome_WidgetWin_1", null);
        if (target != IntPtr.Zero) input = target;
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == 0xff)
        {
            try { ReadMouse(message.LParam); }
            catch (Exception error) { Log("Input error: " + error.Message); }
        }
        base.WndProc(ref message);
    }

    private void ReadMouse(IntPtr rawInput)
    {
        uint length = 0;
        uint headerSize = (uint)(8 + IntPtr.Size * 2);
        if (Native.GetRawInputData(rawInput, 0x10000003, IntPtr.Zero, ref length, headerSize) == uint.MaxValue) return;
        var data = Marshal.AllocHGlobal((int)length);
        try
        {
            if (Native.GetRawInputData(rawInput, 0x10000003, data, ref length, headerSize) != length) return;
            if (Marshal.ReadInt32(data) != 0 || length < headerSize + 8) return;
            var flags = (ushort)Marshal.ReadInt16(data, (int)headerSize + 4);
            if ((flags & 0x10) != 0) MiddleDown();
            if ((flags & 0x20) != 0) MiddleUp();
        }
        finally { Marshal.FreeHGlobal(data); }
    }

    private void MiddleDown()
    {
        FindInput();
        if (input == IntPtr.Zero || !Native.GetCursorPos(out var point)) return;
        var hit = Native.WindowFromPoint(point);
        if (hit == input || Native.IsChild(input, hit)) return;
        if (!DesktopAt(point)) { Log("Ignored middle click outside Sudoku desktop."); return; }
        var local = point;
        if (!Native.ScreenToClient(input, ref local) || !Native.GetClientRect(input, out var bounds)) return;
        if (local.X < 0 || local.Y < 0 || local.X >= bounds.Right || local.Y >= bounds.Bottom)
        { Log("Ignored middle click outside Sudoku display."); return; }
        pressedInput = input;
        pressedPoint = local;
        Native.PostMessage(input, 0x200, IntPtr.Zero, Coordinates(local));
        if (Native.PostMessage(input, 0x207, new IntPtr(0x10), Coordinates(local)))
            Log($"Middle down forwarded; x={local.X}; y={local.Y}; input={input}.");
        else { pressedInput = IntPtr.Zero; Log("Middle down failed: " + Marshal.GetLastWin32Error()); }
    }

    private void MiddleUp()
    {
        if (pressedInput == IntPtr.Zero) return;
        Native.PostMessage(pressedInput, 0x208, IntPtr.Zero, Coordinates(pressedPoint));
        pressedInput = IntPtr.Zero;
    }

    private static IntPtr Coordinates(Native.Point point) => new(unchecked((point.Y << 16) | (point.X & 0xffff)));

    private static bool DesktopAt(Native.Point point)
    {
        var foreground = Native.GetForegroundWindow();
        if (!IsDesktopWindow(foreground)) return false;
        var underMouse = Native.WindowFromPoint(point);
        if (!IsDesktopWindow(underMouse)) return false;
        // UI Automation distinguishes desktop icons from the empty Explorer list view.
        try
        {
            var element = AutomationElement.FromPoint(new System.Windows.Point(point.X, point.Y));
            for (var depth = 0; element != null && depth < 8; depth++)
            {
                if (element.Current.ControlType == ControlType.ListItem) return false;
                element = TreeWalker.RawViewWalker.GetParent(element);
            }
        }
        catch { return false; }
        return true;
    }

    private static bool IsDesktopWindow(IntPtr window)
    {
        if (window == IntPtr.Zero) return false;
        var root = Native.GetAncestor(window, 2);
        var name = new StringBuilder(256);
        Native.GetClassName(root, name, name.Capacity);
        return name.ToString() is "Progman" or "WorkerW";
    }

    private void Log(string text) => File.AppendAllText(logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + text + Environment.NewLine);

    public void Dispose()
    {
        lifetime.Dispose();
        if (pressedInput != IntPtr.Zero) MiddleUp();
        stopSignal.Dispose();
        player.Dispose();
        DestroyHandle();
    }
}

internal static class Native
{
    [StructLayout(LayoutKind.Sequential)] internal struct Point { internal int X, Y; }
    [StructLayout(LayoutKind.Sequential)] internal struct Rect { internal int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] internal struct RawInputDevice { internal ushort UsagePage, Usage; internal uint Flags; internal IntPtr Target; }
    internal delegate bool EnumWindow(IntPtr window, IntPtr parameter);
    [DllImport("user32.dll")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll", SetLastError = true)] internal static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);
    [DllImport("user32.dll")] internal static extern uint GetRawInputData(IntPtr input, uint command, IntPtr data, ref uint size, uint headerSize);
    [DllImport("user32.dll")] internal static extern bool EnumWindows(EnumWindow callback, IntPtr parameter);
    [DllImport("user32.dll")] internal static extern bool EnumChildWindows(IntPtr parent, EnumWindow callback, IntPtr parameter);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string className, string? title);
    [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr window);
    [DllImport("user32.dll")] internal static extern bool IsChild(IntPtr parent, IntPtr window);
    [DllImport("user32.dll")] internal static extern bool GetCursorPos(out Point point);
    [DllImport("user32.dll")] internal static extern bool ScreenToClient(IntPtr window, ref Point point);
    [DllImport("user32.dll")] internal static extern bool GetClientRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll", SetLastError = true)] internal static extern bool PostMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] internal static extern IntPtr WindowFromPoint(Point point);
    [DllImport("user32.dll")] internal static extern IntPtr GetAncestor(IntPtr window, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern int GetClassName(IntPtr window, StringBuilder name, int capacity);
}
