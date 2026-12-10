namespace Ato.AoC2026.Day05;

internal class RhythmicFactory : IProblem
{
    public string Solve1(string input)
    {
        var allButtons = input
            .Replace('[', ' ')
            .Replace(']', ' ')
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        List<string[]> allButtonPermutations = 
        [
            .. allButtons.Select(b1 => new[] { b1 }),
            .. allButtons.SelectMany(b1 => allButtons.Select(b2 => new[] { b1, b2 })),
            .. allButtons.SelectMany(b1 => allButtons.SelectMany(b2 => allButtons.Select(b3 => new[] { b1, b2, b3 }))),
        ];

        HashSet<string> allPossibleDisplays = 
        [
            .. allButtonPermutations.Select(permutation => permutation.Aggregate("0", ApplyInstructions))
        ];

        return allPossibleDisplays
            .Sum(int.Parse)
            .ToString();
    }

    public string Solve2(string input)
    {
        var allButtons = input
            .Replace('[', ' ')
            .Replace(']', ' ')
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        List<string> currentDisplays = ["0"];
        HashSet<string> allPossibleDisplays = ["0"];
        while (currentDisplays.Count > 0)
        {
            currentDisplays =
            [
                .. currentDisplays
                    .SelectMany(display => 
                        allButtons
                            .Select(button => ApplyInstructions(display, button)))
                            .Where(display => display.Length <= 4)
                            .Where(display => !allPossibleDisplays.Contains(display))
            ];

            allPossibleDisplays.UnionWith(currentDisplays);
        }

        return allPossibleDisplays
            .Sum(int.Parse)
            .ToString();
    }

    private static string ApplyInstructions(string display, string instruction)
        => instruction switch
        {
            [var digit] => int.Parse(display) == 0 ? digit.ToString() : string.Concat(display, digit),
            ['*', var digit] => (int.Parse(display) * (digit - '0')).ToString(),
            ['/', var digit] => (int.Parse(display) / (digit - '0')).ToString(),
            [var digit1, '-', '>', var digit2] => display.Replace(digit1, digit2),
            ['o', 'c', 't'] => Convert.ToString(int.Parse(display), 8),
            ['b', 'k', 's', 'p'] => display.Length > 1 ? display[..^1] : "0",
            _ => throw new ArgumentOutOfRangeException($"{instruction} is not a valid instruction"),
        };
}
