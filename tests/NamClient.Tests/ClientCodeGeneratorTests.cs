using NamClient.Web.Services;

namespace NamClient.Tests;

public class ClientCodeGeneratorTests
{
    [Theory]
    // Several words: initials
    [InlineData("First National Bank", "FNB")]
    [InlineData("Hilton Hotel City", "HHC")]
    [InlineData("  Bank   of  China  Ltd ", "BOC")]
    [InlineData("Protea the Gracia", "PTG")]
    [InlineData("Ame Amex Amix", "AAA")]
    // Two words: initials, padded with A
    [InlineData("Binary City", "BCA")]
    [InlineData("Old Mutual", "OMA")]
    [InlineData("Absa Bank", "ABA")]
    // One word: first 3 letters
    [InlineData("Protea", "PRO")]
    [InlineData("Protec", "PRO")]
    [InlineData("apple", "APP")]
    [InlineData("MAL", "MAL")]
    [InlineData("OWL", "OWL")]
    // Fewer than 3 letters: padded with A
    [InlineData("IT", "ITA")]
    [InlineData("MA", "MAA")]
    [InlineData("M", "MAA")]
    [InlineData("A", "AAA")]
    [InlineData("3M", "MAA")]
    // Words without letters are ignored
    [InlineData("Binary City 2", "BCA")]
    [InlineData("123", "AAA")]
    [InlineData("", "AAA")]
    public void BuildPrefix_follows_the_spec_rules(string name, string expected)
    {
        Assert.Equal(expected, ClientCodeGenerator.BuildPrefix(name));
    }

    [Fact]
    public void NextAvailableCode_starts_at_001()
    {
        Assert.Equal("FNB001", ClientCodeGenerator.NextAvailableCode("FNB", []));
    }

    [Fact]
    public void NextAvailableCode_increments_past_used_numbers()
    {
        Assert.Equal("PRO003", ClientCodeGenerator.NextAvailableCode("PRO", ["PRO001", "PRO002"]));
    }

    [Fact]
    public void NextAvailableCode_fills_the_lowest_gap()
    {
        Assert.Equal("PRO002", ClientCodeGenerator.NextAvailableCode("PRO", ["PRO001", "PRO003"]));
    }

    [Fact]
    public void NextAvailableCode_throws_when_all_numbers_are_used()
    {
        var all = Enumerable.Range(1, 999).Select(n => $"ITA{n:D3}");
        Assert.Throws<InvalidOperationException>(() => ClientCodeGenerator.NextAvailableCode("ITA", all));
    }

    [Fact]
    public void Same_prefix_names_get_increasing_numbers()
    {
        var codes = new List<string>();
        foreach (var name in new[] { "M", "M", "M", "MA" })
        {
            codes.Add(ClientCodeGenerator.NextAvailableCode(ClientCodeGenerator.BuildPrefix(name), codes));
        }

        Assert.Equal(["MAA001", "MAA002", "MAA003", "MAA004"], codes);
    }

    [Fact]
    public void Generated_code_is_six_upper_case_alphanumerics()
    {
        var code = ClientCodeGenerator.NextAvailableCode(ClientCodeGenerator.BuildPrefix("protea"), []);
        Assert.Matches("^[A-Z]{3}[0-9]{3}$", code);
    }
}
