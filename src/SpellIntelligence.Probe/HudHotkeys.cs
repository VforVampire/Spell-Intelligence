using System.Runtime.InteropServices;

namespace SpellIntelligence;

internal enum HudKey { None, View, Slot, Hide }

// Polls F7/F8/F9 key state. No hook, and nothing is sent to or consumed from the game.
internal sealed class HudHotkeys
{
    private const int F7 = 0x76;
    private readonly Func<int, bool> down;
    private readonly Func<bool> foreground;
    private readonly bool[] held = new bool[3];

    internal HudHotkeys(Func<int, bool> down, Func<bool> foreground) =>
        (this.down, this.foreground) = (down, foreground);

    internal static HudHotkeys Native() => new(
        key => (GetAsyncKeyState(key) & 0x8000) != 0,
        () => GetWindowThreadProcessId(GetForegroundWindow(), out uint process) != 0 &&
            process == (uint)Environment.ProcessId);

    internal HudKey Poll()
    {
        HudKey pressed = HudKey.None;
        for (int i = 0; i < held.Length; i++)
        {
            bool now = down(F7 + i);
            if (now && !held[i] && pressed == HudKey.None)
                pressed = (HudKey)(i + 1);
            held[i] = now;
        }
        return pressed != HudKey.None && foreground() ? pressed : HudKey.None;
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int key);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
}
