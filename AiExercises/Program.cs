using AiExercises;

string[] samples = ["baykuş", "aabbc", "aabb", "", "fataatfg"]; // beklenen: 0, 4, -1, -1, 7

foreach (string sample in samples)
    Console.WriteLine(FirstUniqueCharacterIndex.ByLinearScan(sample));

foreach (string sample in samples)
    Console.WriteLine(FirstUniqueCharacterIndex.ViaDictionaryOrder(sample));

string[][] anagramSamples =
[
    ["kaya", "yaka", "masa", "asma", "ev"],
    ["eat", "tea", "tan", "ate", "nat", "bat"],
    [""],
    [],
    ["a"],
];

foreach (string[] words in anagramSamples)
    PrintGroups(GroupAnagrams.BySortedKey(words));

static void PrintGroups(List<List<string>> groups) =>
    Console.WriteLine(string.Join(", ", groups.Select(g => $"[{string.Join(", ", g)}]")));

(int[] nums, int k)[] subarraySumSamples =
[
    ([1, 1, 1], 2),
    ([1, 2, 3], 3),
    ([1, -1, 0], 0),
    ([0, 0, 0], 0),
    ([1, 2, -3, 3], 3),
]; // beklenen: 2, 2, 3, 6, 3

foreach (var (nums, k) in subarraySumSamples)
    Console.WriteLine(SubarraySumEqualsK.CountByPrefixSum(nums, k));

string[] longestSubstringSamples = ["abcabcbb", "bbbbb", "pwwkew", "", "abba"]; // beklenen: 3, 1, 3, 0, 2

foreach (string sample in longestSubstringSamples)
    Console.WriteLine(LongestSubstringWithoutRepeatingCharacters.BySlidingWindow(sample));

string[] validParenthesesSamples = ["()", "()[]{}", "(]", "([)]", "{[]}"]; // beklenen: true, true, false, false, true

foreach (string sample in validParenthesesSamples)
    Console.WriteLine(ValidParentheses.IsValidByStack(sample));