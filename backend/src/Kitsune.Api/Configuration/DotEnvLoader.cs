namespace Kitsune.Api.Configuration;

public static class DotEnvLoader
{
    public static void LoadNearestEnvFiles()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (var depth = 0; depth < 6 && directory is not null; depth++, directory = directory.Parent)
        {
            var localEnv = Path.Combine(directory.FullName, ".env.local");
            var standardEnv = Path.Combine(directory.FullName, ".env");

            if (File.Exists(localEnv))
            {
                ApplyEnvFile(localEnv);
                return;
            }

            if (File.Exists(standardEnv))
            {
                ApplyEnvFile(standardEnv);
                return;
            }
        }
    }

    private static void ApplyEnvFile(string path)
    {
        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim().Trim('"').Trim('\'');

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
