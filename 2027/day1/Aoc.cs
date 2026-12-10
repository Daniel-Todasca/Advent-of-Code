namespace aoc;

public class Day7
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("input.txt");
        int[] numbers = [.. lines.Select(int.Parse)];
        Array.Sort(numbers);
        var frequencies = numbers.GroupBy(number => number)
            .OrderByDescending(group => group.Count())
            .ToList();
        var productMax = 1L * frequencies[0].Key * frequencies[1].Key * frequencies[2].Key;
        var productMin = 1L * frequencies[^1].Key * frequencies[^2].Key * frequencies[^3].Key;
        Console.WriteLine(productMax);
        Console.WriteLine(productMin);
    }
}
