using System.IO;
using System.Text;
using System.Text.Json;

namespace lomda.Repositories;

public class HelpRepository
{
    public string LoadHelpText(string basePath)
    {
        string path = Path.Combine(basePath, "help.json");
        if (!File.Exists(path))
            return "Could not find help.json";

        string json = File.ReadAllText(path, Encoding.UTF8);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var sb = new StringBuilder();
        sb.AppendLine(root.GetProperty("title").GetString());
        foreach (var entry in root.GetProperty("instructions").EnumerateArray())
        {
            sb.Append(entry.GetProperty("name").GetString());
            sb.Append(" - ");
            sb.AppendLine(entry.GetProperty("description").GetString());
        }

        sb.AppendLine();
        sb.Append("-made by rna0 \u00a9 2019 - 2026");
        return sb.ToString();
    }
}
