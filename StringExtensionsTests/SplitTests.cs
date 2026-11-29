using System;
using System.Globalization;
using System.Linq;
using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class SplitTests
{
    #region Public Methods

    [Fact]
    public void SplitLines_EmptyLines_KeptOrExcludedByFlag()
    {
        var test = "a\r\n\r\nb\n\nc\rd";

        Assert.Equal(
            expected: ["a", string.Empty, "b", string.Empty, "c", "d"],
            actual: test.SplitLines(false));

        Assert.Equal(
            expected: ["a", "b", "c", "d"],
            actual: test.SplitLines(true));
    }

    [Fact]
    public void SplitLines_ExcludeEmpties_ReturnsNonEmptyLines()
    {
        var test = "C:\\Users\\m\n                C:\\Users\\l";

        Assert.Equal(
            expected: [@"C:\Users\m", @"C:\Users\l"],
            actual: test.SplitLines(true));
    }

    [Fact]
    public void SplitLines_WithoutExcludeEmpties_KeepsEmptyLines()
    {
        var test = "C:\\Users\\m\r\n                C:\\Users\\l";

        Assert.Equal(
            expected: [@"C:\Users\m", @"C:\Users\l"],
            actual: test.SplitLines(false));
    }

    [Fact]
    public void Split_CharDelimiterToInt_ReturnsNumbers()
    {
        Assert.Equal(
            expected: [1, 2, 3],
            actual: "1,2,3".Split<int>(','));
    }

    [Fact]
    public void Split_CharDelimiterToString_ReturnsParts()
    {
        Assert.Equal(
            expected: ["1", "2", "3"],
            actual: "1,2,3".Split<string>(','));
    }

    [Fact]
    public void Split_DefaultCharDelimiterToInt_ReturnsEmpty()
    {
        Assert.Empty("1,2;3".Split<int>(default(char)));
    }

    [Fact]
    public void Split_DefaultCharDelimiterToString_ReturnsWholeValue()
    {
        Assert.Single("1,2;3".Split<string>(default(char)));
    }

    [Fact]
    public void Split_EmptyStringDelimiterToInt_ReturnsEmpty()
    {
        Assert.Empty("1,2;3".Split<int>(default(string)));
        Assert.Empty("1,2;3".Split<int>(string.Empty));
    }

    [Fact]
    public void Split_EmptyStringDelimiterToString_ReturnsWholeValue()
    {
        Assert.Single("1,2;3".Split<string>(default(string)));
        Assert.Single("1,2;3".Split<string>(string.Empty));
    }

    [Fact]
    public void Split_ExcludeEmpties_KeptOrExcludedByFlag()
    {
        Assert.Equal(
            expected: ["1", string.Empty, "3"],
            actual: "1,,3".Split<string>(',', false));

        Assert.Equal(
            expected: ["1", "3"],
            actual: "1,,3".Split<string>(',', true));
    }

    [Fact]
    public void Split_InvalidLength_ThrowsImmediately()
    {
        var length = 0;

        // Must throw at call time, not first at enumeration
        Assert.Throws<ArgumentException>(() => "abc".Split(length));
    }

    [Fact]
    public void Split_MatchingLength_ReturnsEqualParts()
    {
        Assert.Equal(
            expected: ["00", "00"],
            actual: "0000".Split(2));
    }

    [Fact]
    public void Split_MultipleNullableLongs_ReturnsValuesOrNull()
    {
        Assert.Equal(
            expected: [4, 5],
            actual: "4,5".Split<long?>(","));
    }

    [Fact]
    public void Split_NonMatchingLength_ReturnsRemainderAsLastPart()
    {
        Assert.Equal(
            expected: ["00", "00", "0"],
            actual: "00000".Split(2));
    }

    [Fact]
    public void Split_NullableLongWithEmptyDelimiter_ReturnsEmpty()
    {
        Assert.Empty("3".Split<long?>(default(string), true));
    }

    [Fact]
    public void Split_NullWithCharDelimiterToInt_ReturnsEmpty()
    {
        Assert.Empty(default(string).Split<int>(','));
    }

    [Fact]
    public void Split_NullWithCharDelimiterToString_ReturnsEmpty()
    {
        Assert.Empty(default(string).Split<string>(','));
    }

    [Fact]
    public void Split_NullWithStringDelimiterToInt_ReturnsEmpty()
    {
        Assert.Empty(default(string).Split<int>(",;"));
    }

    [Fact]
    public void Split_NullWithStringDelimiterToString_ReturnsEmpty()
    {
        Assert.Empty(default(string).Split<string>(",;"));
    }

    [Fact]
    public void Split_PipeDelimiter_ReturnsParts()
    {
        Assert.Equal(
            expected: "45",
            actual: "45".Split<string>(@"\|").Single());

        Assert.Equal(
            expected: ["4", "5"],
            actual: @"4|5".Split<string>(@"\|"));
    }

    [Theory]
    [InlineData('.')]
    [InlineData('|')]
    [InlineData('(')]
    [InlineData('*')]
    [InlineData('+')]
    [InlineData('\\')]
    [InlineData('^')]
    public void Split_RegexSpecialCharAsDelimiter_SplitsLiterally(char delimiter)
    {
        var text = $"a{delimiter}b{delimiter}c";

        Assert.Equal(
            expected: ["a", "b", "c"],
            actual: text.Split<string>(delimiter));
    }

    [Fact]
    public void Split_SingleNullableLong_ReturnsValue()
    {
        Assert.Equal(
            expected: (long?)3,
            actual: "3".Split<long?>(",").Single());
    }

    [Fact]
    public void Split_StringDelimiterToInt_ReturnsNumbers()
    {
        Assert.Equal(
            expected: [1, 2, 3],
            actual: "1,2;3".Split<int>("[,;]"));
    }

    [Fact]
    public void Split_StringDelimiterToString_ReturnsParts()
    {
        Assert.Equal(
            expected: ["1", "2", "3"],
            actual: "1,2;3".Split<string>("[,;]"));
    }

    [Fact]
    public void Split_StringToDouble_ReturnsNumbers()
    {
        Assert.Equal(
            expected: [1.5, 2.5],
            actual: "1.5;2.5".Split<double>(";"));

        // Culture specific parsing only if explicitly requested
        Assert.Equal(
            expected: [1.5, 2.5],
            actual: "1,5;2,5".Split<double>(
                delimiters: ";",
                provider: CultureInfo.GetCultureInfo("de-DE")));
    }

    [Fact]
    public void Split_StringToEnumAndGuid_ReturnsConvertedValues()
    {
        Assert.Equal(
            expected: [DayOfWeek.Monday, DayOfWeek.Friday],
            actual: "Monday, friday".Split<DayOfWeek>(','));

        var guid = Guid.NewGuid();

        Assert.Equal(
            expected: guid,
            actual: guid.ToString().Split<Guid>(',').Single());
    }

    #endregion Public Methods
}
