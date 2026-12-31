using AiExercises;

string[] samples = ["baykuş", "aabbc", "aabb", "", "fataatfg"]; // beklenen: 0, 4, -1, -1, 7

foreach (string sample in samples)
    Console.WriteLine(FirstUniqueCharacterIndex.ByLinearScan(sample));

foreach (string sample in samples)
    Console.WriteLine(FirstUniqueCharacterIndex.ViaDictionaryOrder(sample));
