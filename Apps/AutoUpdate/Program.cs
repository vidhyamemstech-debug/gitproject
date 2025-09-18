using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace AutoUpdate
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var p = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (File.Exists(p + "\\DBGUPD"))
            {
                Debugger.Launch();
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            UpdateSelf();
            Application.Run(new FrmMain());
        }

        static bool SafeMove(string src, string dest)
        {
            try
            {
                if (File.Exists(dest))
                    File.Delete(dest);
                if (src != null)
                    File.Move(src, dest);
            }
            catch { }
            return false;
        }

        public static void UpdateSelf()
        {
            var p = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var f = p + "\\ECUDiagAutoUpdate.exe";
            var cmdLine = Environment.GetCommandLineArgs();
            if (cmdLine.Length == 2 && cmdLine[1] == "Updated")
            {
                Thread.Sleep(1000);
                SafeMove(null, f + ".exe");
                Process.Start(f);
                Process.GetCurrentProcess().Kill();
            }

            if (Application.ExecutablePath.EndsWith(".exe.exe"))
            {
                Thread.Sleep(1000);
                SafeMove(f + ".exe", f);
                Process.Start(f, "Updated");
                Process.GetCurrentProcess().Kill();
            }

            var f1 = p + "\\ECUDiagAutoUpdate.exe.exe";
            if (File.Exists(f1))
            {
                Process.Start(f1);
                Process.GetCurrentProcess().Kill();
            }

            var f2 = p + "\\Newtonsoft.Json.dll";
            if (File.Exists(f2 + ".new"))
            {
                SafeMove(f2 + ".new", f2);
            }
        }
    }
}
