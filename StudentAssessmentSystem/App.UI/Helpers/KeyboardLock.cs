using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace App.UI.Helpers
{
    public static class KeyboardLock
    {
        private const int LowLevelKeyboardHook = 13;
        private const int KeyDown = 0x0100;
        private const int SystemKeyDown = 0x0104;

        private delegate IntPtr HookProcedure(
            int code,
            IntPtr wParam,
            IntPtr lParam);

        private static readonly HookProcedure Procedure = Callback;
        private static IntPtr hook = IntPtr.Zero;

        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(
            int hookId,
            HookProcedure procedure,
            IntPtr module,
            uint threadId);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hookHandle);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(
            IntPtr hookHandle,
            int code,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetModuleHandle(string moduleName);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int virtualKey);

        public static void Enable()
        {
            if (hook != IntPtr.Zero)
                return;

            using (Process process = Process.GetCurrentProcess())
            using (ProcessModule module = process.MainModule)
            {
                hook = SetWindowsHookEx(
                    LowLevelKeyboardHook,
                    Procedure,
                    GetModuleHandle(module.ModuleName),
                    0);
            }

            if (hook == IntPtr.Zero)
                throw new InvalidOperationException(
                    "The examination keyboard lock could not be enabled.");
        }

        public static void Disable()
        {
            if (hook == IntPtr.Zero)
                return;

            UnhookWindowsHookEx(hook);
            hook = IntPtr.Zero;
        }

        private static IntPtr Callback(
            int code,
            IntPtr wParam,
            IntPtr lParam)
        {
            if (code >= 0 &&
                (wParam == (IntPtr)KeyDown ||
                 wParam == (IntPtr)SystemKeyDown))
            {
                int key = Marshal.ReadInt32(lParam);
                bool alt = (GetAsyncKeyState(0x12) & 0x8000) != 0;
                bool control = (GetAsyncKeyState(0x11) & 0x8000) != 0;
                bool windowsKey = key == 0x5B || key == 0x5C;
                bool altCombination = alt &&
                    (key == 0x09 || key == 0x1B || key == 0x73);
                bool controlEscape = control && key == 0x1B;

                if (windowsKey || altCombination || controlEscape)
                    return (IntPtr)1;
            }

            return CallNextHookEx(
                hook,
                code,
                wParam,
                lParam);
        }
    }
}
