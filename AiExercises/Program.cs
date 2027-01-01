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
]; // beklenen: [kaya, yaka], [masa, asma], [ev] | [eat, tea, ate], [tan, nat], [bat] | [] | (yok) | [a]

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

int[][][] mergeIntervalsSamples =
[
    [[1, 3], [2, 6], [8, 10], [15, 18]],
    [[1, 4], [4, 5]],
    [],
    [[1, 4]],
    [[1, 4], [2, 3]],
]; // beklenen: [1,6], [8,10], [15,18] | [1,5] | (yok) | [1,4] | [1,4]

foreach (int[][] intervals in mergeIntervalsSamples)
    PrintIntervals(MergeIntervals.ByGreedyMerge(intervals));

static void PrintIntervals(int[][] intervals) =>
    Console.WriteLine(string.Join(", ", intervals.Select(i => $"[{i[0]},{i[1]}]")));

char[][][] islandGridSamples =
[
    ToGrid(["11110", "11010", "11000", "00000"]),
    ToGrid(["11000", "11000", "00100", "00011"]),
    ToGrid(["00", "00"]),
    ToGrid(["11", "11"]),
    ToGrid(["1"]),
]; // beklenen: 1, 3, 0, 1, 1

foreach (char[][] grid in islandGridSamples)
    Console.WriteLine(NumberOfIslands.CountIslands(grid));

static char[][] ToGrid(string[] rows) => [.. rows.Select(r => r.ToCharArray())];