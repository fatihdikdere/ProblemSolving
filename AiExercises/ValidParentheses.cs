namespace AiExercises;

// Parantez dizisinin geçerli (dengeli) olup olmadığını kontrol eder.
// Zaman: O(n), Bellek: O(n)
public static class ValidParentheses
{
    private static readonly Dictionary<char, char> ClosingFor = new()
    {
        ['('] = ')',
        ['{'] = '}',
        ['['] = ']',
    };

    // Açılan her parantezi stack'e iter; kapanan parantez geldiğinde
    // stack'in tepesindeki ile eşleşip eşleşmediğine bakar.
    public static bool IsValidByStack(string s)
    {
        var opens = new Stack<char>();

        foreach (var ch in s)
        {
            if (ClosingFor.ContainsKey(ch))
            {
                opens.Push(ch);
                continue;
            }

            if (!opens.TryPop(out var lastOpen) || ClosingFor[lastOpen] != ch)
                return false;
        }

        return opens.Count == 0;
    }
}
