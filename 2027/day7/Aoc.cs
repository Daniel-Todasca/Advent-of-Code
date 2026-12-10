using System.Text.RegularExpressions;

namespace aoc;

public record Operation(int Type, int X, int Y, string Point1 = "", string Point2 = "");

// Maps the equation: Var = Scale * X + Constant, Scale can be 0 or 1
public record Equation(string Var, double Scale, double Constant, string X);

public class Day7
{
    private static Regex RegexAt = new(@"([a-zA-Z]+) is at (\d+),(\d+)");
    private static Regex RegexFrom = new(@"([a-zA-Z]+) is ([+-]\d+),([+-]\d+) from ([a-zA-Z]+)");
    private static Regex RegexBetween = new(@"([a-zA-Z]+) is between ([a-zA-Z]+) and ([a-zA-Z]+)");
    private static Dictionary<string, Operation> operations = new();
    private static Dictionary<string, (int X, int Y)> memorization = new();

    private static (int X, int Y) GetCoordinates(string point)
    {
        if (memorization.ContainsKey(point))
            return memorization[point];

        var operation = operations[point];
        (int X, int Y) answer;
        switch (operation.Type)
        {
            case 1:
                answer = (operation.X, operation.Y);
                break;

            case 2:
                var parent = operation.Point1;
                var coord = GetCoordinates(parent);
                answer = (coord.X + operation.X, coord.Y + operation.Y);
                break;

            case 3:
                var left = GetCoordinates(operation.Point1);
                var right = GetCoordinates(operation.Point2);
                answer = ((left.X + right.X) / 2, (left.Y + right.Y) / 2);
                break;

            default:
                Console.WriteLine("Unknown operation type");
                return (0, 0);
        }
        
        memorization[point] = answer;
        return answer;
    }

    static void Main()
    {
        string[] lines = File.ReadAllLines("input.txt");

        foreach (var line in lines)
        {
            Match m;
            if ((m = RegexAt.Match(line)).Success)
                operations[m.Groups[1].Value] = new(1, int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value));
            else if ((m = RegexFrom.Match(line)).Success)
                operations[m.Groups[1].Value] = new(2, int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value), m.Groups[4].Value);
            else if ((m = RegexBetween.Match(line)).Success)
                operations[m.Groups[1].Value] = new(3, 0, 0, m.Groups[2].Value, m.Groups[3].Value);
            else
                Console.WriteLine($"Unrecognized line format: {line}");
        }

        var coord = GetCoordinates("SHOVEL");
        Console.WriteLine($"SHOVEL coordinates: ({coord.X}, {coord.Y})");

        // TODO: equation solver
        // var coordX = GetCoordinates("X");
        // Console.WriteLine($"X coordinates: ({coordX.X}, {coordX.Y})");
    }
}
