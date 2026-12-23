using System.Runtime.InteropServices;

namespace DesktopFontChooserWin11
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            // --version (or -v): print the name and version and exit, without opening a window or asking for
            // Administrator. This is a WinExe, which has no console of its own, so attach to the one it was
            // started from to print.
            if (args.Length == 1 && (args[0] == "--version" || args[0] == "-v"))
            {
                AttachConsole(AttachParentProcess);
                var v = typeof(Program).Assembly.GetName().Version;
                Console.WriteLine($"DesktopFontChooserWin11 {v?.Major}.{v?.Minor}.{v?.Build}");
                return 0;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            return 0;
        }

        private const int AttachParentProcess = -1;

        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processId);
    }
}
