using GanhoCapital.CLI.IO;
using FluentAssertions;

public class JsonInputTests
{
    [Fact]
    public void DeveQuebrarPorLinhaVazia_E_JuntarMultiplasLinhas()
    {
        var txt = """
        [{"operation":"buy","unit-cost":10.00,"quantity":100},
         {"operation":"sell","unit-cost":15.00,"quantity":50}]

        [{"operation":"buy","unit-cost":20.00,"quantity":10},{"operation":"sell","unit-cost":50.00,"quantity":10}]
        """;

        var reader = new StringReader(txt);
        var blocks = JsonInput.ReadJsonBlocks(reader).ToArray();

        blocks.Should().HaveCount(2);
        blocks[0].Should().StartWith("[").And.EndWith("]");
        blocks[1].Should().StartWith("[").And.EndWith("]");
    }
}
