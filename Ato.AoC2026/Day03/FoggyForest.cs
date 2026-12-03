namespace Ato.AoC2026.Day03;

internal class FoggyForest : IProblem
{
    public string Solve1(string input)
    {
        var map = input
            .Split(Environment.NewLine)
            .Select(x => x.ToCharArray())
            .ToArray();

        var squareCount = 0;
        for (int row = 0; row < map.Length; row++)
        {
            for (int col = 0; col < map[row].Length; col++)
            {
                if (map[row][col] != '#')
                {
                    continue;
                }

                for (int squareLenght = 1; squareLenght < map.Length; squareLenght++)
                {
                    var highRow = row + squareLenght;
                    var highCol = col + squareLenght;

                    if (highRow >= map.Length || 
                        highCol >= map[row].Length)
                    {
                        break;
                    }

                    if (map[row][highCol] == '#' && 
                        map[highRow][col] == '#' &&
                        map[highRow][highCol] == '#')
                    {
                        squareCount++;
                    }
                }
            }
        }

        return squareCount.ToString();
    }

    public string Solve2(string input)
    {
        var map = input
            .Split(Environment.NewLine)
            .Select(x => x.ToCharArray())
            .ToArray();

        var squareCount = 0;
        for (int c1Row = 0; c1Row < map.Length; c1Row++)
        {
            for (int c1Col = 0; c1Col < map[c1Row].Length; c1Col++)
            {
                if (map[c1Row][c1Col] != '#')
                {
                    continue;
                }

                for (int c2Row = c1Row; c2Row < map.Length; c2Row++)
                {
                    for (int c2Col = c1Col + 1; c2Col < map[c2Row].Length; c2Col++)
                    {
                        if (map[c2Row][c2Col] != '#')
                        {
                            continue;
                        }

                        var delta1 = c2Row - c1Row;
                        var delta2 = c2Col - c1Col;

                        var c3Row = c2Row + delta2;
                        var c3Col = c2Col - delta1;

                        var c4Row = c1Row + delta2;
                        var c4Col = c1Col - delta1;

                        if (c3Row < 0 || c3Row >= map.Length ||
                            c3Col < 0 || c3Col >= map[c3Row].Length ||
                            c4Row < 0 || c4Row >= map.Length ||
                            c4Col < 0 || c4Col >= map[c4Row].Length)
                        {
                            continue;
                        }

                        if (map[c3Row][c3Col] == '#' &&
                            map[c4Row][c4Col] == '#')
                        {
                            squareCount++;
                        }
                    }
                }
            }
        }

        return squareCount.ToString();
    }
}
