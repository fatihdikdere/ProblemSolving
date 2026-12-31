namespace AiExercises;

// Toplamı k olan alt dizi (subarray) sayısı.
// Zaman: O(n), Bellek: O(n)
public static class SubarraySumEqualsK
{
    // Prefix sum ile çözer: her adımda, o ana kadarki toplam - k değerine
    // daha önce kaç kez ulaşıldığını sayar (o noktalardan şu ana kadar olan
    // alt dizilerin toplamı k eder).
    public static long CountByPrefixSum(int[] nums, int k)
    {
        long count = 0;
        int prefixSum = 0;
        var prefixSumCounts = new Dictionary<int, int> { [0] = 1 };

        foreach (var num in nums)
        {
            prefixSum += num;

            if (prefixSumCounts.TryGetValue(prefixSum - k, out int times))
                count += times;

            prefixSumCounts[prefixSum] = prefixSumCounts.GetValueOrDefault(prefixSum) + 1;
        }

        return count;
    }
}
