using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class JsonStorage
{
    private static readonly string FilePath;

    static JsonStorage()
    {
        // Resolve project root (NOT bin folder)
        string projectRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..")
        );

        // Point to Data folder
        string dataDir = Path.Combine(projectRoot, "Data");

        // Ensure Data folder exists
        Directory.CreateDirectory(dataDir);

        // Final file path
        FilePath = Path.Combine(dataDir, "journals.json");
    }

    public List<JournalData> Load()
    {
        if (!File.Exists(FilePath))
            return new List<JournalData>();

        string json = File.ReadAllText(FilePath);

        return JsonSerializer.Deserialize<List<JournalData>>(json)
               ?? new List<JournalData>();
    }

    public void Save(List<JournalData> journals)
    {
        string json = JsonSerializer.Serialize(
            journals,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(FilePath, json);
    }
}
