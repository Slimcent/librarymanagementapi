using System;
using System.IO;

namespace Library.API.Configuration
{
    public static class EnvironmentConfiguration
    {
        public static void Load()
        {
            DirectoryInfo directory =
                new DirectoryInfo(Directory.GetCurrentDirectory());

            while (directory != null)
            {
                string filePath = Path.Combine(
                    directory.FullName, ".env");

                if (File.Exists(filePath))
                {
                    LoadFile(filePath);
                    return;
                }

                directory = directory.Parent;
            }
        }

        private static void LoadFile(string filePath)
        {
            foreach (string line in File.ReadLines(filePath))
            {
                string value = line.Trim();

                if (string.IsNullOrWhiteSpace(value) ||
                    value.StartsWith("#"))
                {
                    continue;
                }

                int separatorIndex = value.IndexOf('=');

                if (separatorIndex <= 0)
                {
                    continue;
                }

                string key = value.Substring(0, separatorIndex).Trim();

                string environmentValue = value
                    .Substring(separatorIndex + 1)
                    .Trim();

                if (environmentValue.Length >= 2 &&
                    ((environmentValue.StartsWith("\"") &&
                      environmentValue.EndsWith("\"")) ||
                     (environmentValue.StartsWith("'") &&
                      environmentValue.EndsWith("'"))))
                {
                    environmentValue = environmentValue.Substring(
                        1, environmentValue.Length - 2);
                }

                if (Environment.GetEnvironmentVariable(key) == null)
                {
                    Environment.SetEnvironmentVariable(
                        key, environmentValue);
                }
            }
        }
    }
}