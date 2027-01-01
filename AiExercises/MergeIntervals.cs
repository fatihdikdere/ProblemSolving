namespace AiExercises;

// Çakışan (overlapping) aralıkları tek bir aralıkta birleştirir.
// Zaman: O(n log n), Bellek: O(n)
public static class MergeIntervals
{
    // Aralıkları başlangıca göre sıralar, sonra sırayla tarayıp bir
    // öncekiyle çakışanları birleştirir (greedy). Girdi dizisini ve onun
    // alt dizilerini değiştirmemek için kopyalar üzerinde çalışır.
    public static int[][] ByGreedyMerge(int[][] intervals)
    {
        var sorted = intervals.OrderBy(i => i[0]).ToArray();
        var merged = new List<int[]>();

        foreach (var current in sorted)
        {
            if (merged.Count == 0 || merged[^1][1] < current[0])
                merged.Add([current[0], current[1]]);
            else
                merged[^1][1] = Math.Max(merged[^1][1], current[1]);
        }

        return [.. merged];
    }
}
