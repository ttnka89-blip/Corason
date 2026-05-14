namespace Corason.Models;

public class JsonAnalysisResult
{
    public int ObjectCount { get; set; }
    public int ArrayCount { get; set; }
    public int PropertyCount { get; set; }
    public int MaxDepth { get; set; }
    public List<string> DuplicateKeys { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();

    public override string ToString()
    {
        return $"Objects: {ObjectCount}\nArrays: {ArrayCount}\nProperties: {PropertyCount}\nMax depth: {MaxDepth}\nDuplicate keys: {string.Join(", ", DuplicateKeys)}\nRecommendations:\n- {string.Join("\n- ", Recommendations)}";
    }
}
