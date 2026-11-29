using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class CleanTests
{
    #region Private Fields

    private const string Given = "ÁĂÂÄÀĀĄÅÃÆĆČÇĈĊĎĐÉĔĚÊËĖÈĒĘŊÐĞĢĜĠĤĦÍĬÎÏİÌĪĮĨĴĶĹĽĻĿŁĲŒŃŇŅÑÓŎÔÖÒŌØÕŐŔŘŖŚŠŞŜŤŢŦÞŮÚŬÛÜŰÙŪŲŨŴÝŶŸŹŽŻáăâäàāąåãæćčçĉċďđıéĕěêëėèēęŋðğģĝġĥħíĭîïìīįĩĵķĸĺľļŀłĳœſńňņŉñóŏôöòōøõőŕřŗśšşŝßťţŧþůúŭûüűùūųũŵýŷÿźžż";

    #endregion Private Fields

    #region Public Methods

    [Fact]
    public void RemoveAccents()
    {
        var result = Given.RemoveAccents();

        Assert.Equal(
            expected: "AAAAAAAAAÆCCCCCDĐEEEEEEEEEŊÐGGGGHĦIIIIIIIIIJKLLLĿŁĲŒNNNNOOOOOOØOORRRSSSSTTŦÞUUUUUUUUUUWYYYZZZaaaaaaaaaæcccccdđıeeeeeeeeeŋðgggghħiiiiiiiijkĸlllŀłĳœſnnnŉnooooooøoorrrssssßttŧþuuuuuuuuuuwyyyzzz",
            actual: result);
    }

    [Theory]
    [InlineData("Ulm Hbf")]
    [InlineData("")]
    [InlineData(" ")]
    public void RemoveAccentsWithoutAccents(string value)
    {
        Assert.Same(
            expected: value,
            actual: value.RemoveAccents());
    }

    [Theory]
    [InlineData("ABCDEF", "Abcdef")]
    [InlineData("abcdef", "Abcdef")]
    [InlineData("Abcdef", "Abcdef")]
    [InlineData("a", "A")]
    [InlineData("  aBC ", "Abc")]
    public void ToCamelCases(string value, string expected)
    {
        Assert.Equal(
            expected: expected,
            actual: value.ToCamelCases());
    }

    [Fact]
    public void ToCamelCasesWithNull()
    {
        Assert.Null(((string?)null).ToCamelCases());
    }

    [Fact]
    public void ToStandardChars()
    {
        var result = Given.ToStandardChars();

        Assert.Equal(
            expected: "AAAAAAAAAACCCCCDDEEEEEEEEENDGGGGHHIIIIIIIIIJKLLLLLIONNNNOOOOOOOOORRRSSSSTTTPUUUUUUUUUUWYYYZZZaaaaaaaaaacccccddieeeeeeeeendgggghhiiiiiiiijkkllllliosnnnnnooooooooorrrssssstttpuuuuuuuuuuwyyyzzz",
            actual: result);
    }

    [Fact]
    public void ToStandardCharsWithMixedContent()
    {
        Assert.Equal(
            expected: "Zurich Dorf 12!",
            actual: "Zürich Ðorf 12!".ToStandardChars());
    }

    [Theory]
    [InlineData("Ulm Hbf")]
    [InlineData("")]
    [InlineData(" ")]
    public void ToStandardCharsWithoutReplacements(string value)
    {
        Assert.Same(
            expected: value,
            actual: value.ToStandardChars());
    }

    #endregion Public Methods
}
