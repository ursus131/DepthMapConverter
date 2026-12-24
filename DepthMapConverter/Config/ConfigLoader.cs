using System;
using System.IO;
using System.Text.Json;

namespace DepthMapConverter.Config
{
    public class ConfigLoader
    {
        public AppConfig Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    $"Файл конфигурации не найден: {filePath}"
                );
            }

            string json = File.ReadAllText(filePath);

            AppConfig? config = JsonSerializer.Deserialize<AppConfig>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            if (config == null)
            {
                throw new InvalidOperationException(
                    "Не удалось прочитать конфигурацию."
                );
            }

            return config;
        }
    }
}