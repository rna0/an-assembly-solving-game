using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using lomda.Models;

namespace lomda.Repositories;

public class QuestionRepository
{
    private List<Question>? _questions;

    public int Count => _questions?.Count ?? 0;

    public string? Load(string basePath)
    {
        string path = Path.Combine(basePath, "questions.json");
        if (!File.Exists(path))
            return "Could not find questions.json";

        string json = File.ReadAllText(path, Encoding.UTF8);
        using var doc = JsonDocument.Parse(json);
        var array = doc.RootElement.GetProperty("questions");

        _questions = new List<Question>();
        foreach (var q in array.EnumerateArray())
        {
            var stack = new List<int>();
            foreach (var val in q.GetProperty("stack").EnumerateArray())
                stack.Add(val.GetInt32());

            var steps = new List<string>();
            if (q.TryGetProperty("steps", out var stepsEl))
                foreach (var s in stepsEl.EnumerateArray())
                    steps.Add(s.GetString() ?? "");

            _questions.Add(new Question(
                Stack: stack,
                A: q.GetProperty("A").GetInt32(),
                B: q.GetProperty("B").GetInt32(),
                C: q.GetProperty("C").GetInt32(),
                Text: q.GetProperty("text").GetString() ?? "",
                Solution: q.GetProperty("solution").GetString() ?? "",
                OptimalLines: q.GetProperty("optimalLines").GetInt32(),
                Steps: steps));
        }

        return null;
    }

    public Question Get(int oneBasedIndex) => _questions![oneBasedIndex - 1];
}
