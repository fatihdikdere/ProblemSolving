namespace AiExercises;

// İlk tekrar etmeyen karakterin indeksi, yoksa -1
// Zaman: O(n), Bellek: O(k), k = farklı karakter sayısı
public static class FirstUniqueCharacterIndex
{
    // Tek geçişte karakterleri sayar, ikinci geçişte string sırasıyla ilk
    // benzersiz karakteri bulur.
    public static int ByLinearScan(string s)
    {
        var charCount = new Dictionary<char, int>();

        foreach (char c in s)
            charCount[c] = charCount.GetValueOrDefault(c) + 1;

        for (int i = 0; i < s.Length; i++)
            if (charCount[s[i]] == 1) return i;

        return -1;
    }

    // Dictionary'nin ekleme sırasını koruduğu varsayımına dayanır (CLR'de böyle
    // davranır ama bu dil/BCL tarafından garanti edilmez), sonra IndexOf ile
    // string ikinci kez taranır. ByLinearScan'e göre daha kırılgan ve daha az
    // verimli; karşılaştırma amacıyla burada tutuluyor.
    public static int ViaDictionaryOrder(string s)
    {
        var charCount = new Dictionary<char, int>();

        foreach (char c in s)
            charCount[c] = charCount.GetValueOrDefault(c) + 1;

        if (!charCount.ContainsValue(1))
            return -1;

        char firstUniqueChar = charCount.First(x => x.Value == 1).Key;

        return s.IndexOf(firstUniqueChar);
    }
}
