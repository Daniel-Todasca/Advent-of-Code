using System.Text.RegularExpressions;

namespace aoc;

public class Operation
{
    public int Type { get; set;}
    public int X { get; set; }
    public int Y { get; set; }
    public string Point1 { get; set; } = "";
    public string Point2 { get; set; } = "";
}

public class Day7
{
    private static Regex RegexAt = new Regex(@"([a-zA-Z]+) is at (\d+),(\d+)");
    private static Regex RegexFrom = new Regex(@"([a-zA-Z]+) is ([+-]\d+),([+-]\d+) from ([a-zA-Z]+)");
    private static Regex RegexBetween = new Regex(@"([a-zA-Z]+) is between ([a-zA-Z]+) and ([a-zA-Z]+)");
    private static Dictionary<string, Operation> operations = new Dictionary<string, Operation>();
    private static Dictionary<string, (int X, int Y)> memorization = new Dictionary<string, (int X, int Y)>();

    private static (int X, int Y) GetCoordinates(string point)
    {
        if (memorization.ContainsKey(point))
            return memorization[point];

        if (!operations.ContainsKey(point))
        {
            Console.WriteLine($"Could not find: {point}");
            return (-1, -1);
        }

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

    static void Main(string[] args)
    {
        string[] lines = File.ReadAllLines("input.txt");

        foreach (var line in lines)
        {
            if (RegexAt.IsMatch(line))
            {
                var match = RegexAt.Match(line);
                operations[match.Groups[1].Value] = new Operation
                {
                    X = int.Parse(match.Groups[2].Value),
                    Y = int.Parse(match.Groups[3].Value),
                    Type = 1
                };
            } 
            else if (RegexFrom.IsMatch(line))
            {
                var match = RegexFrom.Match(line);
                operations[match.Groups[1].Value] = new Operation
                {
                    X = int.Parse(match.Groups[2].Value),
                    Y = int.Parse(match.Groups[3].Value),
                    Point1 = match.Groups[4].Value,
                    Type = 2
                };
            }
            else if (RegexBetween.IsMatch(line))
            {
                var match = RegexBetween.Match(line);
                operations[match.Groups[1].Value] = new Operation
                {
                    X = 0,
                    Y = 0,
                    Point1 = match.Groups[2].Value,
                    Point2 = match.Groups[3].Value,
                    Type = 3
                };
            }
        }

        var coord = GetCoordinates("SHOVEL");
        Console.WriteLine($"SHOVEL coordinates: ({coord.X}, {coord.Y})");

        // TODO: equation solver
        // var coordX = GetCoordinates("X");
        // Console.WriteLine($"X coordinates: ({coordX.X}, {coordX.Y})");
    }
}
