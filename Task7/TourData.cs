using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Task7
{
    public static class TourData
    {
        public static List<Tour> All { get; private set; } = new();

        public static List<string> AllTypes { get; private set; } = new();

        private static readonly string JsonFile =
            Path.Combine(AppContext.BaseDirectory, "tours.json");

        public static void Load()
        {
            if (!File.Exists(JsonFile))
            {
                throw new FileNotFoundException($"Файл данных не найден: {JsonFile}");
            }

            var json = File.ReadAllText(JsonFile);
            All = JsonSerializer.Deserialize<List<Tour>>(json) ?? new List<Tour>();

            AllTypes = All
                .SelectMany(t => t.Types)
                .Distinct()
                .OrderBy(t => t)
                .ToList();
        }
    }
}
