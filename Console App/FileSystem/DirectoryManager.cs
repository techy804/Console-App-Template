using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using App.Data;

namespace App.FileSystem
{
    public interface IDirectoryManager
    {
        void CreateCombinerDirectories(AppConfig config);
        void ClearDirectory(string path, bool recursive = true);
        Task<bool> CopyDirectory(string sourceDir, string destinationDir, bool recursive);
        string GetCachePath(AppConfig config, params string[] segments);
    }

    public class DirectoryManager : IDirectoryManager
    {
        public void CreateCombinerDirectories(AppConfig config)
        {
            if (config.OutputPath == null)
                throw new InvalidOperationException("Output path not configured");

            Directory.CreateDirectory(Path.Combine(config.OutputPath, "Cache", "vanilla"));
            Directory.CreateDirectory(Path.Combine(config.OutputPath, "Cache", "running"));
            Directory.CreateDirectory(Path.Combine(config.OutputPath, "Cache", "export"));
            Directory.CreateDirectory(Path.Combine(config.OutputPath, "Cache", "Logs"));
        }

        public void ClearDirectory(string path, bool recursive = true)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive);
            }
        }

        public string GetCachePath(AppConfig config, params string[] segments)
        {
            if (config.OutputPath == null)
                throw new InvalidOperationException("Output path not configured");

            var parts = new List<string> { config.OutputPath, "Cache" };
            parts.AddRange(segments);
            return Path.Combine(parts.ToArray());
        }

        // This method copies a directory. C+P from Microsoft Docs: https://learn.microsoft.com/en-us/dotnet/standard/io/how-to-copy-directories
        public async Task<bool> CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            // Get information about the source directory
            var dir = new DirectoryInfo(sourceDir);

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();

            // Create the destination directory
            Directory.CreateDirectory(destinationDir);

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }

            // If recursive and copying subdirectories, recursively call this method
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
            return true;
        }
    }
}