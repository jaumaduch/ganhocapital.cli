using System.Text;

namespace GanhoCapital.CLI.IO;

public static class JsonInput
{
    public static IEnumerable<string> ReadJsonBlocks(TextReader reader)
    {
        var sb = new StringBuilder();
        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (sb.Length > 0)
                {
                    yield return sb.ToString().Trim();
                    sb.Clear();
                }
                continue;
            }

            if (sb.Length > 0) sb.Append(' ');
            sb.Append(line.Trim());
        }

        if (sb.Length > 0)
            yield return sb.ToString().Trim();
    }
}
