namespace Ato.AoC2026.Day02;

internal class FulminatingFarmland : IProblem
{
    public string Solve1(string input)
    {
        var totalMoves = input.Aggregate(
            0,
            (currentMoves, nextColor) =>
            {
                var targetColor = nextColor switch
                {
                    'r' => 0,
                    'o' => 1,
                    'y' => 2,
                    'g' => 3,
                    'b' => 4,
                    'v' => 5,
                    _ => throw new ArgumentOutOfRangeException($"{nextColor} is not a valid target")
                };

                var currentColor = currentMoves % 6;
                
                if (currentColor == targetColor)
                {
                    return currentMoves + 6;
                }

                return currentMoves + (targetColor - currentColor + 6) % 6;
            });

        return totalMoves.ToString();
    }

    public string Solve2(string input)
    {
        var MaximumMoves = input.Select(
            x => x switch
            {
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                'r' => 6,
                _ => throw new ArgumentOutOfRangeException($"{x} is not a valid target")
            })
            .OrderByDescending(x => x)
            .Aggregate(
            0,
            (currentMoves, nextColor) =>
            {
                var targetColor = nextColor % 6;
                var currentColor = currentMoves % 6;

                if (currentColor == targetColor)
                {
                    return currentMoves + 6;
                }

                return currentMoves + (targetColor - currentColor + 6) % 6;
            });

        return MaximumMoves.ToString();
    }
}
