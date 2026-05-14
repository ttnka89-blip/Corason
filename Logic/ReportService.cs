using Corason.Models;

namespace Corason.Logic;

public class ReportService
{
    public void ExportReport(string path, List<JsonDocument> documents, JsonAnalysisResult? analysis = null)
    {
        var categories = new HashSet<string>(documents.Select(d => d.Category));
        var lines = new List<string>
        {
            "CORASON ANALYTICAL REPORT",
            $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
            $"Total documents: {documents.Count}",
            $"Unique categories: {categories.Count}",
            "",
            "Documents:"
        };

        foreach (var document in documents)
        {
            lines.Add($"#{document.Id} | {document.Name} | {document.Category} | Priority: {document.Priority}");
        }

        if (analysis is not null)
        {
            lines.Add("");
            lines.Add("JSON analysis:");
            lines.Add(analysis.ToString());
        }

        File.WriteAllLines(path, lines);
    }
}
