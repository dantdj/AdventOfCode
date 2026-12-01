namespace Day1;

internal class Program
{
    static void Main(string[] args)
    {
        var input = File.ReadAllLines("../../../input.txt").Select(int.Parse).ToList();
        Console.WriteLine($"Part 1: {PartOne(input)}");
        Console.WriteLine($"Part 2: {PartTwo(input)}");
    }

    static int PartOne(List<int> input)
    {
        var freq = new Dictionary<int, int>();
        foreach (var num in input)
        {
            freq.TryGetValue(num, out var count);
            freq[num] = count + 1;
        }

        return freq
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Aggregate(1, (current, kvp) => current * kvp.Key);
    }
    
    static int PartTwo(List<int> input)
    {
        var freq = new Dictionary<int, int>();
        foreach (var num in input)
        {
            freq.TryGetValue(num, out var count);
            freq[num] = count + 1;
        }

        return freq
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Aggregate(1, (current, kvp) => current * kvp.Key);
    }
}