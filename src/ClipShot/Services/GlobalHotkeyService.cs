using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace ClipShot.Services;

public sealed class GlobalHotkeyService : IDisposable
{
    private readonly Dictionary<int, Action> _handlers = new();
    private readonly Dictionary<string, int> _idsByName = new();
    private int _nextId = 9000;
    private HwndSource? _source;

    public void Register(IntPtr windowHandle, string name, string gesture, Action handler)
    {
        if (!TryParseGesture(gesture, out var modifiers, out var key))
            return;

        Unregister(name);
        var id = _nextId++;
        if (!RegisterHotKey(windowHandle, id, modifiers, key))
            return;

        _handlers[id] = handler;
        _idsByName[name] = id;
    }

    public void AttachMessageHook(Window window)
    {
        _source = HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
        _source?.AddHook(WndProc);
    }

    public void UnregisterAll(IntPtr windowHandle)
    {
        foreach (var id in _handlers.Keys.ToList())
            UnregisterHotKey(windowHandle, id);
        _handlers.Clear();
        _idsByName.Clear();
    }

    public void Unregister(string name)
    {
        if (!_idsByName.TryGetValue(name, out var id))
            return;
        _handlers.Remove(id);
        _idsByName.Remove(name);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int wmHotkey = 0x0312;
        if (msg == wmHotkey)
        {
            var id = wParam.ToInt32();
            if (_handlers.TryGetValue(id, out var action))
            {
                action();
                handled = true;
            }
        }
        return IntPtr.Zero;
    }

    private static bool TryParseGesture(string gesture, out uint modifiers, out uint key)
    {
        modifiers = 0;
        key = 0;
        if (string.IsNullOrWhiteSpace(gesture))
            return false;

        var parts = gesture.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return false;

        for (var i = 0; i < parts.Length - 1; i++)
        {
            modifiers |= (uint)(parts[i].ToUpperInvariant() switch
            {
                "ALT" => 0x0001,
                "CONTROL" or "CTRL" => 0x0002,
                "SHIFT" => 0x0004,
                "WIN" or "WINDOWS" => 0x0008,
                _ => 0
            });
        }

        var keyToken = parts[^1];
        if (keyToken.Length == 1)
        {
            key = (uint)KeyInterop.VirtualKeyFromKey((Key)Enum.Parse(typeof(Key), keyToken.ToUpperInvariant()));
            return key != 0;
        }

        if (Enum.TryParse<Key>(keyToken, ignoreCase: true, out var wpfKey))
        {
            key = (uint)KeyInterop.VirtualKeyFromKey(wpfKey);
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        _source?.RemoveHook(WndProc);
        _source = null;
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
