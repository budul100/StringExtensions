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
    public void RemoveAccents_AccentedText_ReturnsPlainText()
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
    public void RemoveAccents_WithoutAccents_ReturnsSameInstance(string value)
    {
        Assert.Same(
            expected: value,
            actual: value.RemoveAccents());
    }

    [Fact]
    public void ToCamelCases_Null_ReturnsNull()
    {
        Assert.Null(((string?)null).ToCamelCases());
    }

    [Theory]
    [InlineData("ABCDEF", "Abcdef")]
    [InlineData("abcdef", "Abcdef")]
    [InlineData("Abcdef", "Abcdef")]
    [InlineData("a", "A")]
    [InlineData("  aBC ", "Abc")]
    public void ToCamelCases_Value_ReturnsCamelCase(string value, string expected)
    {
        Assert.Equal(
            expected: expected,
            actual: value.ToCamelCases());
    }

    [Fact]
    public void ToStandardChars_MixedContent_ReplacesOnlySpecialChars()
    {
        Assert.Equal(
            expected: "Zurich Dorf 12!",
            actual: "Zürich Ðorf 12!".ToStandardChars());
    }

    [Fact]
    public void ToStandardChars_SpecialChars_ReturnsStandardChars()
    {
        var result = Given.ToStandardChars();

        Assert.Equal(
            expected: "AAAAAAAAAACCCCCDDEEEEEEEEENDGGGGHHIIIIIIIIIJKLLLLLIONNNNOOOOOOOOORRRSSSSTTTPUUUUUUUUUUWYYYZZZaaaaaaaaaacccccddieeeeeeeeendgggghhiiiiiiiijkkllllliosnnnnnooooooooorrrssssstttpuuuuuuuuuuwyyyzzz",
            actual: result);
    }

    [Theory]
    [InlineData("Ulm Hbf")]
    [InlineData("")]
    [InlineData(" ")]
    public void ToStandardChars_WithoutReplacements_ReturnsSameInstance(string value)
    {
        Assert.Same(
            expected: value,
            actual: value.ToStandardChars());
    }

    #endregion Public Methods
}
