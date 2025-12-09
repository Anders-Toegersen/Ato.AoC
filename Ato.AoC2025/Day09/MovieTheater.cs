namespace Ato.AoC2025.Day09;

internal class MovieTheater : IProblem
{
    public string Solve1(string input)
    {
        var redTiles = input
            .Split(Environment.NewLine)
            .Select(x => x.Split(','))
            .Select(x => (X: int.Parse(x[0]), Y: int.Parse(x[1])))
            .ToArray();

        var tileSquareCounts = new List<long>();
        for (int i = 0; i < redTiles.Length; i++)
        {
            for (int j = i + 1; j < redTiles.Length; j++)
            {
                tileSquareCounts.Add(
                    SquareTileCount((redTiles[i].X, redTiles[i].Y), (redTiles[j].X, redTiles[j].Y)));
            }
        }

        return tileSquareCounts.Max().ToString();
    }

    public string Solve2(string input)
    {
        var redTiles = input
            .Split(Environment.NewLine)
            .Select(x => x.Split(','))
            .Select(x => (X: int.Parse(x[0]), Y: int.Parse(x[1])))
            .ToArray();

        var redGreenTiles = BorderTiles(redTiles);
        redGreenTiles = FloodFillBorderTiles((redTiles[0].X + 100, redTiles[0].Y + 100), redGreenTiles);

        var tileSquareCounts = new List<long>();
        for (int i = 0; i < redTiles.Length; i++)
        {
            for (int j = i + 1; j < redTiles.Length; j++)
            {
                var square = BorderTiles(
                [
                    (redTiles[i].X, redTiles[i].Y),
                    (redTiles[i].X, redTiles[j].Y),
                    (redTiles[j].X, redTiles[j].Y),
                    (redTiles[j].X, redTiles[i].Y),
                ]);

                if (square.IsSubsetOf(redGreenTiles))
                {
                    tileSquareCounts.Add(
                        SquareTileCount(
                            (redTiles[i].X, redTiles[i].Y), 
                            (redTiles[j].X, redTiles[j].Y)));
                }
            }
        }

        return tileSquareCounts.Max().ToString();
    }

    private static long SquareTileCount((int, int) from, (int, int) to)
        => (Math.Abs((long)to.Item1 - from.Item1) + 1L) * (Math.Abs((long)to.Item2 - from.Item2) + 1L);

    private static HashSet<(int, int)> BorderTiles((int X, int Y)[] corners) 
        => corners
            .Zip(
                corners.Skip(1).Append(corners[0]), 
                (firstCorner, secondCorner) => (firstCorner, secondCorner))
            .SelectMany(
                side => side.firstCorner.X == side.secondCorner.X
                    ? Enumerable.Range(
                        Math.Min(side.firstCorner.Y, side.secondCorner.Y),
                        Math.Abs(side.firstCorner.Y - side.secondCorner.Y) + 1)
                        .Select(y => (side.firstCorner.X, y))
                    : Enumerable.Range(
                        Math.Min(side.firstCorner.X, side.secondCorner.X),
                        Math.Abs(side.firstCorner.X - side.secondCorner.X) + 1)
                        .Select(x => (x, side.firstCorner.Y)))
            .ToHashSet();

    // does not work on large dataset
    private static HashSet<(int, int)> FloodFillBorderTiles((int X, int Y) floodFrom, HashSet<(int X, int Y)> tiles)
    {
        var floodQueue = new Queue<(int X, int Y)>();
        
        floodQueue.Enqueue(floodFrom);
        
        while (floodQueue.Count > 0)
        {
            var tile = floodQueue.Dequeue();

            var neighbors = new List<(int, int)>
            {
                (tile.X - 1, tile.Y),
                (tile.X + 1, tile.Y),
                (tile.X, tile.Y - 1),
                (tile.X, tile.Y + 1),
            };

            foreach (var neighbor in neighbors)
            {
                if (tiles.Add(neighbor))
                {
                    floodQueue.Enqueue(neighbor);
                }
            }
        }

        return tiles;
    }
}