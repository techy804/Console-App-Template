namespace App.Data
{
    public class AppConfig
    {
        public string? OutputPath { get; set; }
        public int Amount { get; set; } = 1;
        public bool verboseLogging { get; set; } = false;
        public bool win { get; set; } = true;
        public string? WorkingDirectory { get; set; }
        public static AppConfig LoadFromEnvironment()
        {
            var config = new AppConfig();

            // Load from environment variables
            if (int.TryParse(Environment.GetEnvironmentVariable("APP_EXPORT_CACHE_CAP_MB"), out var cap))
                config.Amount = cap;

            return config;
        }
    }
}