namespace AutoRent.Services.Configuration
{
    public static class EnvLoader
    {
        public static void Load()
        {
            var envPath = FindEnvFile();
            if (envPath == null)
            {
                MapEnvironment();
                return;
            }

            foreach (var rawLine in File.ReadAllLines(envPath))
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith('#'))
                {
                    continue;
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0)
                {
                    continue;
                }

                var key = line[..separatorIndex].Trim();
                var value = line[(separatorIndex + 1)..].Trim().Trim('"');

                Environment.SetEnvironmentVariable(key, value);
            }

            MapFromEnv("CONNECTION_STRING", "ConnectionStrings__DefaultConnection");
            MapFromEnv("JWT_SECRET_KEY", "JwtToken__SecretKey");
        }

        public static void MapEnvironment()
        {
            MapFromEnv("CONNECTION_STRING", "ConnectionStrings__DefaultConnection");
            MapFromEnv("JWT_SECRET_KEY", "JwtToken__SecretKey");
        }

        private static void MapFromEnv(string sourceKey, string targetKey)
        {
            var sourceValue = Environment.GetEnvironmentVariable(sourceKey);
            if (!string.IsNullOrWhiteSpace(sourceValue))
            {
                Environment.SetEnvironmentVariable(targetKey, sourceValue);
            }
        }

        private static string? FindEnvFile()
        {
            foreach (var startPath in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var directory = new DirectoryInfo(startPath);
                while (directory != null)
                {
                    var candidate = Path.Combine(directory.FullName, ".env");
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }

                    directory = directory.Parent;
                }
            }

            return null;
        }
    }
}
