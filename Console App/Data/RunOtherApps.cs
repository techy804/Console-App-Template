using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Data
{
    internal class RunOtherApps
    {
        public static async Task RunOtherApp()
        {
            using (var process = new Process())
            {
                if (OperatingSystem.IsWindows())
                {
                    process.StartInfo.FileName = "C:\\Windows\\System32\\cmd.exe";
                    process.StartInfo.Arguments =
                        $"ver";
                }
                else if (OperatingSystem.IsLinux())
                {
                    process.StartInfo.FileName = "/bin/bash";
                    process.StartInfo.Arguments =
                        $"ls -l";
                }

                process.StartInfo.CreateNoWindow = false;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.Start();

                string output = await process.StandardOutput.ReadToEndAsync();
                Console.WriteLine(output);

                await process.WaitForExitAsync();
            }
        }
    }
}
