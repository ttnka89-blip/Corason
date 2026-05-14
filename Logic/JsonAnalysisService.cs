using System.Text.Json;
using Corason.Models;

namespace Corason.Logic;

public class JsonAnalysisService
{
    public JsonAnalysisResult Analyze(string json)
    {
        var result = new JsonAnalysisResult();
        var duplicateKeys = new HashSet<string>();
        using var document = JsonDocument.Parse(json);
        AnalyzeElement(document.RootElement, result, 1, duplicateKeys);

        result.DuplicateKeys = duplicateKeys.ToList();

        if (result.MaxDepth > 4)
            result.Recommendations.Add("Reduce excessive nesting to simplify data processing.");
        if (result.DuplicateKeys.Count > 0)
            result.Recommendations.Add("Check duplicate keys because they can make data ambiguous.");
        if (result.PropertyCount > 20)
            result.Recommendations.Add("Split large JSON into smaller logical blocks.");
        if (result.Recommendations.Count == 0)
            result.Recommendations.Add("The JSON structure is clear and does not require optimization.");

        return result;
    }

    private void AnalyzeElement(JsonElement element, JsonAnalysisResult result, int depth, HashSet<string> duplicates)
    {
        result.MaxDepth = Math.Max(result.MaxDepth, depth);

        if (element.ValueKind == JsonValueKind.Object)
        {
            result.ObjectCount++;
            var localKeys = new HashSet<string>();
            foreach (var property in element.EnumerateObject())
            {
                result.PropertyCount++;
                if (!localKeys.Add(property.Name)) duplicates.Add(property.Name);
                AnalyzeElement(property.Value, result, depth + 1, duplicates);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            result.ArrayCount++;
            foreach (var item in element.EnumerateArray())
            {
                AnalyzeElement(item, result, depth + 1, duplicates);
            }
        }
    }
}
