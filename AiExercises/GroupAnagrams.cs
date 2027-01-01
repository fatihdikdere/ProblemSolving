namespace AiExercises;

// Kelimeleri anagram gruplarına ayırır (aynı harflerin farklı dizilimi).
// Zaman: O(n * k log k), Bellek: O(n * k), n = kelime sayısı, k = en uzun kelimenin uzunluğu
public static class GroupAnagrams
{
    // Her kelimenin harflerini sıralayarak anahtar üretir; aynı anahtara
    // sahip kelimeler aynı grupta toplanır.
    public static List<List<string>> BySortedKey(string[] words)
    {
        var groups = new Dictionary<string, List<string>>();

        foreach (var word in words)
        {
            var letters = word.ToCharArray();

            Array.Sort(letters);

            var key = new string(letters);

            if (groups.TryGetValue(key, out var group))
                group.Add(word);
            else
                groups[key] = [word];
        }

        return [.. groups.Values];
    }
}
