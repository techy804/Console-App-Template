using App.Data;
using System.Reflection;
using System.Text.Json;

namespace App.Core
{
    public interface IConfigurationService
    {
        AppConfig Config { get; }
        void LoadConfiguration(string? configPath = null);
        void SaveConfiguration(string? configPath = null);
        void UpdateConfiguration(Action<AppConfig> updateAction);
    }

    public class ConfigurationService : IConfigurationService
    {
        private AppConfig _config;
        private readonly string _defaultConfigPath;

        public AppConfig Config => _config;

        public ConfigurationService()
        {
            var pwd = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
            _defaultConfigPath = Path.Combine(pwd, "App.config.json");
            _config = AppConfig.LoadFromEnvironment();

            // Set defaults
            _config.WorkingDirectory = pwd;
            _config.OutputPath = Path.Combine(pwd, "output");
        }

        public void LoadConfiguration(string? configPath = null)
        {
            configPath ??= _defaultConfigPath;

            if (File.Exists(configPath))
            {
                try
                {
                    var json = File.ReadAllText(configPath);
                    var loaded = JsonSerializer.Deserialize<AppConfig>(json);
                    if (loaded != null)
                    {
                        _config = loaded;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load configuration: {ex.Message}");
                }
            }
        }

        public void SaveConfiguration(string? configPath = null)
        {
            configPath ??= _defaultConfigPath;

            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                var json = JsonSerializer.Serialize(_config, options);
                File.WriteAllText(configPath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save configuration: {ex.Message}");
            }
        }

        public void UpdateConfiguration(Action<AppConfig> updateAction)
        {
            updateAction(_config);
        }
    }
}