namespace Ato.AoC2026.Day04;

internal class PerilousPier : IProblem
{
    public string Solve1(string input)
    {
        var barcodes = input
            .Split(Environment.NewLine)
            .ToList();

        var instructionLengths = barcodes.Select(barcode =>
        {
            var patternLength = 1;
            do
            {
                var index = 0;
                var pattern = Enumerable.Repeat('?', patternLength).ToArray();

                do
                {
                    var current = barcode[index];
                    var position = index % patternLength;

                    if (pattern[position] == '?')
                    {
                        pattern[position] = current;
                    }
                    else if (current != '?' && current != pattern[position])
                    {
                        break;
                    }

                } while (++index < barcode.Length);

                if (index == barcode.Length)
                {
                    return patternLength;
                }

            } while (++patternLength <= barcode.Length);

            return barcode.Length;
        });

        return instructionLengths
            .Sum()
            .ToString();
    }

    public string Solve2(string input)
    {
        var barcode = input.ReplaceLineEndings(string.Empty);
        var patternLength = 1;

        do
        {
            var index = 0;
            var pattern = Enumerable.Repeat('?', patternLength).ToArray();

            do
            {
                var current = barcode[index];
                var position = index % patternLength;

                if (pattern[position] == '?')
                {
                    pattern[position] = current;
                }
                else if (current != '?' && current != pattern[position])
                {
                    break;
                }

            } while (++index < barcode.Length);

            if (index == barcode.Length)
            {
                return patternLength.ToString();
            }

        } while (++patternLength <= barcode.Length);

        return patternLength.ToString();
    }
}
