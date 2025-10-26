using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.Win32;

namespace DigiarjuApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string install = GetInstallPath();
                string jre     = Path.Combine(install, "runtime", "jre", "bin", "java.exe");
                string jar     = Path.Combine(install, "lib", "digiarjuapp.jar");
                string log     = Path.Combine(install, "logs", "launcher.log");

                if (!File.Exists(jar))
                    throw new FileNotFoundException("JAR not found: " + jar);

                var psi = new ProcessStartInfo
                {
                    FileName = File.Exists(jre) ? jre : "java",
                    Arguments = $"-jar \"{jar}\" {string.Join(" ", args)}",
                    WorkingDirectory = install,
                    UseShellExecute = false
                };

                Directory.CreateDirectory(Path.GetDirectoryName(log));
                File.AppendAllText(log, $"[{DateTime.Now}] START {psi.FileName} {psi.Arguments}\n");

                using var p = Process.Start(psi);
                p.WaitForExit();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Launcher error: " + ex.Message);
                Environment.Exit(1);
            }
        }

        static string GetInstallPath()
        {
            try
            {
                using var k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\DigiarjuApp");
                if (k?.GetValue("InstallPath") is string s && Directory.Exists(s))
                    return s;
            }
            catch { }
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        }
    }
}
