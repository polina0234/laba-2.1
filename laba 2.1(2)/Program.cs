using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        // Створюємо початковий словник
        Dictionary<int, string> originalDict = new Dictionary<int, string>
        {
            { 1, "Один" }, { 5, "П'ять" }, { 10, "Десять" },
            { 15, "П'ятнадцять" }, { 20, "Двадцять" }, { 25, "Двадцять п'ять" },
            { 30, "Тридцять" }, { 35, "Тридцять п'ять" }, { 40, "Сорок" }
        };

        Console.WriteLine("Початковий словник:");
        foreach (var kvp in originalDict)
            Console.WriteLine($"[{kvp.Key}] = \"{kvp.Value}\"");

        int threshold = 20;
        Console.WriteLine($"Порогове значення ключа: {threshold}");

        // фільтруємо словник
        Dictionary<int, string> filteredDict = new Dictionary<int, string>();
        foreach (var kvp in originalDict)
            if (kvp.Key >= threshold)
                filteredDict.Add(kvp.Key, kvp.Value);

        Console.WriteLine("Відфільтрований словник (ключі >= 20):");
        foreach (var kvp in filteredDict)
            Console.WriteLine($"  [{kvp.Key}] = \"{kvp.Value}\"");

        // зберігаємо у JSON 
        string jsonFilePath = "filtered_dictionary.json";
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
             Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        string jsonString = JsonSerializer.Serialize(filteredDict, options);
        File.WriteAllText(jsonFilePath, jsonString);

        Console.WriteLine($"Результат збережено у файл: {jsonFilePath}");
        Console.WriteLine("Вміст JSON файлу:");
        Console.WriteLine(File.ReadAllText(jsonFilePath));
    }
}
