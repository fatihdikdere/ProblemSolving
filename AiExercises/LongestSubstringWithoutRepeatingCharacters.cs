namespace AiExercises;

// Tekrar eden karakter içermeyen en uzun ardışık alt dizinin uzunluğu.
// Zaman: O(n), Bellek: O(k), k = farklı karakter sayısı
public static class LongestSubstringWithoutRepeatingCharacters
{
    // Kayan pencere (sliding window): her karakterin son görüldüğü indeksi
    // tutar; bir karakter tekrar edince pencere başlangıcını onun bir
    // sonrasına kaydırır.
    public static int BySlidingWindow(string s)
    {
        var lastSeenAt = new Dictionary<char, int>();
        int start = 0, best = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (lastSeenAt.TryGetValue(s[i], out int prev))
                start = Math.Max(start, prev + 1);

            lastSeenAt[s[i]] = i;
            best = Math.Max(best, i - start + 1);
        }

        return best;
    }
}
