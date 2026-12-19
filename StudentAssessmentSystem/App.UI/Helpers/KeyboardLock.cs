using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace App.UI.Helpers
{
    // Define keyboard lock.
    public static class KeyboardLock
    {
        // Keep the controls and form state.
        private const int LowLevelKeyboardHook = 13;
        private const int KeyDown = 0x0100;
        private const int SystemKeyDown = 0x0104;
        private const int KeyUp = 0x0101;
        private const int SystemKeyUp = 0x0105;
        private const int AltDownFlag = 0x20;

        // Count each blocked key press only once until it is released.
        private static readonly HashSet<int> blockedKeys = new HashSet<int>();
        private static Action blockedShortcut;

        // Handle hook procedure.
        private delegate IntPtr HookProcedure(
            int code,
            IntPtr wParam,
            IntPtr lParam);

        private static readonly HookProcedure Procedure = Callback;
        private static IntPtr hook = IntPtr.Zero;

        [DllImport("user32.dll")]
        // Set windows hook ex.
        private static extern IntPtr SetWindowsHookEx(
            int hookId,
            HookProcedure procedure,
            IntPtr module,
            uint threadId);

        [DllImport("user32.dll")]
        // Handle unhook windows hook ex.
        private static extern bool UnhookWindowsHookEx(IntPtr hookHandle);

        [DllImport("user32.dll")]
        // Handle call next hook ex.
        private static extern IntPtr CallNextHookEx(
            IntPtr hookHandle,
            int code,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        // Get module handle.
        private static extern IntPtr GetModuleHandle(string moduleName);

        [DllImport("user32.dll")]
        // Get async key state.
        private static extern short GetAsyncKeyState(int virtualKey);

        // Start the lock and report blocked shortcut attempts.
        public static void Enable(Action onBlockedShortcut = null)
        {
            blockedShortcut = onBlockedShortcut;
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

        // Handle disable.
        public static void Disable()
        {
            blockedShortcut = null;
            blockedKeys.Clear();

            if (hook == IntPtr.Zero)
                return;

            UnhookWindowsHookEx(hook);
            hook = IntPtr.Zero;
        }

        // Block restricted shortcuts and report a new attempt, not auto-repeat.
        private static IntPtr Callback(
            int code,
            IntPtr wParam,
            IntPtr lParam)
        {
            if (code >= 0)
            {
                int key = Marshal.ReadInt32(lParam);

                // Release the blocked key even if Alt was released first.
                if (wParam == (IntPtr)KeyUp ||
                    wParam == (IntPtr)SystemKeyUp)
                {
                    if (blockedKeys.Remove(key))
                        return (IntPtr)1;
                }
                else if (wParam == (IntPtr)KeyDown ||
                    wParam == (IntPtr)SystemKeyDown)
                {
                    // The low-level keyboard event carries the Alt modifier flag.
                    bool alt = (Marshal.ReadInt32(lParam, 8) & AltDownFlag) != 0 ||
                        (GetAsyncKeyState(0x12) & 0x8000) != 0;
                    bool control = (GetAsyncKeyState(0x11) & 0x8000) != 0;
                    bool windowsKey = key == 0x5B || key == 0x5C;
                    bool altCombination = alt &&
                        (key == 0x09 || key == 0x1B || key == 0x73);
                    bool controlEscape = control && key == 0x1B;

                    if (blockedKeys.Contains(key))
                        return (IntPtr)1;

                    if (windowsKey || altCombination || controlEscape)
                    {
                        blockedKeys.Add(key);

                        // The form queues the warning outside the keyboard hook.
                        Action notify = blockedShortcut;
                        if (notify != null)
                            notify();

                        return (IntPtr)1;
                    }
                }
            }

            return CallNextHookEx(
                hook,
                code,
                wParam,
                lParam);
        }
    }
}
