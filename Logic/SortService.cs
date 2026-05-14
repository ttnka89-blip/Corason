using Corason.Models;

namespace Corason.Logic;

public class SortService
{
    public void QuickSortByCategoryAndPriority(List<JsonDocument> documents)
    {
        QuickSort(documents, 0, documents.Count - 1);
    }

    private void QuickSort(List<JsonDocument> items, int left, int right)
    {
        if (left >= right) return;
        var pivotIndex = Partition(items, left, right);
        QuickSort(items, left, pivotIndex - 1);
        QuickSort(items, pivotIndex + 1, right);
    }

    private int Partition(List<JsonDocument> items, int left, int right)
    {
        var pivot = items[right];
        var i = left - 1;
        for (var j = left; j < right; j++)
        {
            if (Compare(items[j], pivot) <= 0)
            {
                i++;
                (items[i], items[j]) = (items[j], items[i]);
            }
        }
        (items[i + 1], items[right]) = (items[right], items[i + 1]);
        return i + 1;
    }

    private int Compare(JsonDocument a, JsonDocument b)
    {
        var categoryCompare = string.Compare(a.Category, b.Category, StringComparison.OrdinalIgnoreCase);
        if (categoryCompare != 0) return categoryCompare;
        return a.Priority.CompareTo(b.Priority);
    }
}
