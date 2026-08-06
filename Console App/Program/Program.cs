using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using App.Core;
using App.Data;
using App.FileSystem;
using App.Logging;

namespace App
{
    class Program
    {
        private const double Version = 1.0;
        private static IConfigurationService? _config;
        private static IDirectoryManager? _directoryManager;

        static async Task Main(string[] args)
        {
            Console.WriteLine($"Console App v{Version}.0");

            SetupServices();

            // Setup logging
            var logPath = SetupLogging(_config!.Config.OutputPath);

            using (var consoleLogger = new ConsoleLogger(logPath))
            {
                try
                {
                    if (args == null || args.Length == 0)
                    {
                        await RunAppVersion();
                    }
                    else
                    {
                        await RunCommand(args);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fatal error: {ex.Message}");
                    Console.WriteLine(ex.StackTrace);
                    Environment.Exit(1);
                }
            }
        }

        static void SetupServices()
        {
            // Create all services manually
            var config = new ConfigurationService();
            var directoryManager = new DirectoryManager();
            var fileLinker = new FileLinker();
            _config = config;
            _directoryManager = directoryManager;
        }


        static string SetupLogging(string? outputPath)
        {
            outputPath ??= Path.Combine(Directory.GetCurrentDirectory(), "output");

            var logsDir = Path.Combine(outputPath, "Cache", "Logs");
            Directory.CreateDirectory(logsDir);

            var timestamp = DateTime.Now.ToString("yyMMddHHmmss");
            var logFile = Path.Combine(logsDir, $"{timestamp}.txt");
            File.Create(logFile).Close();

            return logFile;
        }

        static string[] opArgs = { };
        static string[] reqArgs = { };
        static async Task seperateOptionArgs(string[] args)
        {

            var opArgParse = 0;
            string[] singleOptions = { "-help", "v", "-lose", "-bake" };
            int opArgCount = 0;
            int reqArgCount = 0;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].StartsWith("-"))
                {
                    Array.Resize(ref opArgs, opArgCount + 1);
                    opArgs[opArgCount] = args[i];
                    foreach (string singleOption in singleOptions)
                    {
                        if (!args[i].EndsWith(singleOption))
                        {
                            opArgParse++;
                        }
                        else
                        {
                            opArgCount++;
                        }
                    }
                    
                }
                else if (!args[i].StartsWith("-"))
                {
                    if (opArgParse == 0)
                    {
                        Array.Resize(ref reqArgs, reqArgCount + 1);
                        reqArgs[reqArgCount] = args[i];
                        reqArgCount++;
                    }
                    else
                    {
                        opArgs[opArgCount] = opArgs[opArgCount] + " " + args[i];
                        opArgParse--;
                        opArgCount++;
                    }
                }
            }

        }

        static async Task RunCommand(string[] args)
        {
            await seperateOptionArgs(args);
            var command = reqArgs[0].ToLower();

            switch (command)
            {
                case "exit":
                    break;
                case "config":
                    await HandleConfig(args);
                    break;

                case "console":
                    if (args.Length > 1)
                    {
                        var loadPath = args.Length > 1 ? args[1] : null;
                        _config?.LoadConfiguration(loadPath);
                        Console.WriteLine($"Configuration loaded from {(loadPath ?? "default path")}");
                    }
                    await RunConsoleApp();
                    break;

                case "clear":
                    HandleClear(args);
                    break;

                case "help":
                    ShowHelp(args);
                    break;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    Console.WriteLine("Use 'App.exe help' for available commands");
                    break;
            }
        }
        static async Task HandleConfig(string[] args)
        {
            await seperateOptionArgs(args);
            if (reqArgs.Length < 3)
            {
                Console.WriteLine("Usage: App.exe config [update] c.[setting] [Value] save? [configPath?]");
                return;
            }
            var subcommand = args[1].ToLower();
            var savePath = args.Length > 4 ? args[5] : null;
            switch (subcommand) {
                case "update":
                    if (args.Length < 4)
                    {
                        Console.WriteLine("Usage: App.exe config update c.[setting] [Value] save? [configPath?]");
                        return;
                    }

                    if (File.Exists(savePath))
                    {
                        _config?.LoadConfiguration(savePath);
                        Console.WriteLine($"Configuration loaded from {savePath}");
                    }
                    var setting = args[2];
                    var value = args[3];
                    switch (setting)
                    {
                        case "c.outputpath":
                            _config?.UpdateConfiguration(c => c.OutputPath = value);
                            break;
                        case "c.verboselogging":
                            _config?.UpdateConfiguration(c => c.verboseLogging = bool.Parse(value));
                            break;
                        case "c.win":
                            _config?.UpdateConfiguration(c => c.win = bool.Parse(value));
                            break;
                        default:
                            Console.WriteLine($"Unknown setting: {setting}");
                            Console.WriteLine("Use 'App.exe help config' for usage");
                            break;
                    }
                    break;

                default:
                    Console.WriteLine($"Unknown config subcommand: {subcommand}");
                    Console.WriteLine("Use 'App.exe help config' for usage");
                    break;
            }
            if (args.Length > 4)
            {

                _config?.SaveConfiguration(savePath);
                Console.WriteLine($"Configuration saved to {(savePath ?? "default path")}");
                return;
            }
        }
        

        static void HandleClear(string[] args)
        {
            string target = args.Length > 1 ? args[1] : "runningCache";
            Clear(target);
        }
        public static void Clear(string target = "runningCache")
        {
            var outputPath = _config.Config.OutputPath;
            if (string.IsNullOrEmpty(outputPath))
                return;

            switch (target.ToLower())
            {
                case "runningcache":
                    _directoryManager.ClearDirectory(Path.Combine(outputPath, "Cache", "running"));
                    break;

                case "cache":
                    _directoryManager.ClearDirectory(Path.Combine(outputPath, "Cache"));
                    break;

                case "output":
                    _directoryManager.ClearDirectory(outputPath);
                    break;

                case "result":
                    _directoryManager.ClearDirectory(Path.Combine(outputPath, "result"));
                    break;

                default:
                    Console.WriteLine($"Unknown clear target: {target}");
                    break;
            }
        }
        static async Task RunAppVersion()
        {
            //Console.WriteLine("Read the README for Operating Instructions\n");

            Console.WriteLine("If you want to use the classic console version, enter \"console\" or leave blank.\nIf you want to enter the menu, enter \"menu\". Otherwise enter in a command\n");
            var iknowwhatwearegonnadotodayferb = Console.ReadLine();
            if (iknowwhatwearegonnadotodayferb == "menu")
            {
                Console.WriteLine("Menu is not implemented yet, please use the console version");
                await RunConsoleApp();
            }
            else if (iknowwhatwearegonnadotodayferb != "console" && !string.IsNullOrWhiteSpace(iknowwhatwearegonnadotodayferb))
            {
                var args = Regex.Split(iknowwhatwearegonnadotodayferb, "(?:^| )(\"(?:[^\"]+|\"\")*\"|[^ ]*)");
                args = args.Where(arg => !string.IsNullOrWhiteSpace(arg)).ToArray();
                args = args.Select(arg => arg.Trim('"')).ToArray();
                Console.WriteLine("\nargs: \n");
                for (int i = 0; i < args.Length; i++)
                {
                    Console.WriteLine(args[i]);
                }
                Console.WriteLine("");
                await RunCommand(args);
                if (args != null && args.Length > 0 && args[0].ToLower() != "exit")
                {
                    await RunAppVersion();
                }
            }
            else
            {
                await RunConsoleApp();
            }
        }

        static async Task RunConsoleApp()
        {

            // Original message
            Console.WriteLine("Insert the path to the vanilla data.win, or type \"skip\" if want skip to compare and combine:");
            var vanillaPath = Console.ReadLine()?.Replace("\"", "");

            // Original cleanup message
            Console.WriteLine("Press Enter To Clean up (Will delete temp files) and exit");
            Console.ReadLine();
            Clear();
            Environment.Exit(1); // Original behavior
        }

        static void ShowHelp(string[] args)
        {
            if (args.Length > 1)
            {
                ShowCommandHelp(args[1]);
            }
            else
            {
                Console.WriteLine("Available commands:");
                Console.WriteLine("  help       - Display command help");
                Console.WriteLine("  clear      - Clear temporary files");
                Console.WriteLine("  config     - Update configuration");
                Console.WriteLine("\nUse 'App.exe help [command]' for detailed help");
            }
        }

        static void ShowCommandHelp(string command)
        {
            switch (command.ToLower())
            {
                case "config":
                    Console.WriteLine("\nConfig Command:");
                    Console.WriteLine("  Save and update configuration settings");
                    Console.WriteLine("\nUsage:");
                    Console.WriteLine("  App.exe config update c.[setting] [Value] save? [configPath?]");
                    Console.WriteLine("\nSettings:");
                    Console.WriteLine("  c.outputpath           - Base output directory. Default: ./output");
                    Console.WriteLine("  c.chapteramount        - Number of chapters to patch. Default: 1)");
                    Console.WriteLine("  c.verboselogging       - Whether verbose logging is enabled (true/false). Default: false");
                    break;
                case "clear":
                    Console.WriteLine("\nClear Command:");
                    Console.WriteLine("  Clears temporary files and directories");
                    Console.WriteLine("\nUsage:");
                    Console.WriteLine("  App.exe clear [Target?] [OutputPath?]");
                    Console.WriteLine("\nTargets:");
                    Console.WriteLine("  runningCache - Clear running cache (default)");
                    Console.WriteLine("  cache        - Clear all cache");
                    Console.WriteLine("  output       - Clear entire output directory");
                    break;

                default:
                    Console.WriteLine($"No help available for command: {command}");
                    break;
            }
        }
    }
}