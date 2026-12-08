using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace tb_vol_scroll.Classes.Helpers
{
    internal static class RuntimeDiagnostics
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWow64Process2(IntPtr process, out ushort processMachine, out ushort nativeMachine);

        // Run the packaged EXE itself so this reports its architecture, not PowerShell's.
        public static void Write(string path)
        {
            using (var process = Process.GetCurrentProcess())
            {
                ushort processMachine, nativeMachine;
                if (!IsWow64Process2(process.Handle, out processMachine, out nativeMachine))
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                ushort machine = processMachine == 0 ? nativeMachine : processMachine;
                string architecture = machine == 0xAA64 ? "ARM64" : machine == 0x8664 ? "x64" : "x86";
                File.WriteAllText(path, "Version: " + typeof(RuntimeDiagnostics).Assembly.GetName().Version +
                    "\r\nProcess architecture: " + architecture +
                    "\r\nNative execution: " + (processMachine == 0) +
                    "\r\n64-bit process: " + Environment.Is64BitProcess +
                    "\r\nSettings: " + System.Configuration.ConfigurationManager.OpenExeConfiguration(
                        System.Configuration.ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath + "\r\n");
            }
        }
    }
}
