using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        string fileName = "data.json";

        // --- 書き込み ---
        var data = new Dictionary<string, object>
        {
            ["id"] = 100,
            ["name"] = "sample",
            ["active"] = true,
            ["items"] = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object> { ["key"] = "A", ["value"] = 10 },
                new Dictionary<string, object> { ["key"] = "B", ["value"] = 20 }
            }
        };

        var options = new JsonSerializerOptions { WriteIndented = true };

        try
        {
            // JSON ファイルに書き込み
            string jsonString = JsonSerializer.Serialize(data, options);
            File.WriteAllText(fileName, jsonString);
            Console.WriteLine("data.json written");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error writing file: " + ex.Message);
            return;
        }

        // --- 読み込み ---
        try
        {
            string readJson = File.ReadAllText(fileName);
            // JSON を Dictionary としてデシリアライズ
            var readData = JsonSerializer.Deserialize<Dictionary<string, object>>(readJson);

            // インデント付きで出力
            string output = JsonSerializer.Serialize(readData, options);
            Console.WriteLine("\nRead from data.json:");
            Console.WriteLine(output);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error reading file: " + ex.Message);
        }
    }
}
