namespace Ato.AoC2026.Day01;

internal class DustyShed : IProblem
{
    public string Solve1(string input)
    {
        var ContainerIdCount = input.Split(Environment.NewLine)
            .Aggregate(
                new Dictionary<string, int>(), 
                (idCount, key) => 
                {
                    if (!idCount.TryAdd(key, 1))
                    {
                        idCount[key]++;
                    }

                    return idCount;
                });

        var mostCommonProduct = ContainerIdCount.OrderByDescending(x => x.Value)
            .Select(x => int.Parse(x.Key))
            .Take(3)
            .Aggregate((current, next) => current * next)
            .ToString();

        return mostCommonProduct;
    }

    public string Solve2(string input)
    {
        var ContainerIdCount = input.Split(Environment.NewLine)
            .Aggregate(
                new Dictionary<string, int>(),
                (idCount, key) =>
                {
                    if (!idCount.TryAdd(key, 1))
                    {
                        idCount[key]++;
                    }

                    return idCount;
                });

        var leastCommonProduct = ContainerIdCount.OrderBy(x => x.Value)
            .Select(x => int.Parse(x.Key))
            .Take(3)
            .Aggregate((current, next) => current * next)
            .ToString();

        return leastCommonProduct;
    }
}