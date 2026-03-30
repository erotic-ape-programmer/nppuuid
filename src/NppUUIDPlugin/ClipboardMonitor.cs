using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NppUUIDPlugin
{
    public class ClipboardMonitor
    {
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

        public const int WM_CLIPBOARDUPDATE = 0x031D;

        private IntPtr _hwnd;
        private bool _registered;

        public bool IsPaused { get; private set; }

        public event Action<string> ClipboardTextChanged;

        public void Register(IntPtr hwnd)
        {
            _hwnd = hwnd;
            _registered = AddClipboardFormatListener(hwnd);
        }

        public void Unregister()
        {
            if (_registered)
            {
                RemoveClipboardFormatListener(_hwnd);
                _registered = false;
            }
        }

        public void Pause() { IsPaused = true; }
        public void Resume() { IsPaused = false; }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
        }

        public void ProcessClipboardUpdate()
        {
            if (IsPaused)
                return;

            try
            {
                if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    ClipboardTextChanged?.Invoke(text);
                }
                else
                {
                    ClipboardTextChanged?.Invoke(null);
                }
            }
            catch
            {
                // Clipboard locked by another app -- silently skip
            }
        }
    }
}
