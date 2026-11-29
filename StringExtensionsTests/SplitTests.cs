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
    public void SplitEmptyWithCharDelimiterToInt()
    {
        Assert.Empty(default(string).Split<int>(','));
    }

    [Fact]
    public void SplitEmptyWithCharDelimiterToString()
    {
        Assert.Empty(default(string).Split<string>(','));
    }

    [Fact]
    public void SplitEmptyWithStringDelimiterToInt()
    {
        Assert.Empty(default(string).Split<int>(",;"));
    }

    [Fact]
    public void SplitEmptyWithStringDelimiterToString()
    {
        Assert.Empty(default(string).Split<string>(",;"));
    }

    [Fact]
    public void SplitLengthWithInvalidLength()
    {
        var length = 0;

        // Must throw at call time, not first at enumeration
        Assert.Throws<ArgumentException>(() => "abc".Split(length));
    }

    [Fact]
    public void SplitLinesWithEmptyLines()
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
    public void SplitLinesWithExclude()
    {
        var test = "C:\\Users\\m\n                C:\\Users\\l";

        Assert.Equal(
            expected: [@"C:\Users\m", @"C:\Users\l"],
            actual: test.SplitLines(true));
    }

    [Fact]
    public void SplitLinesWithoutExclude()
    {
        var test = "C:\\Users\\m\r\n                C:\\Users\\l";

        Assert.Equal(
            expected: [@"C:\Users\m", @"C:\Users\l"],
            actual: test.SplitLines(false));
    }

    [Fact]
    public void SplitMatchingLength()
    {
        Assert.Equal(
            expected: ["00", "00"],
            actual: "0000".Split(2));
    }

    [Fact]
    public void SplitNonMatchingLength()
    {
        Assert.Equal(
            expected: ["00", "00", "0"],
            actual: "00000".Split(2));
    }

    [Fact]
    public void SplitStringToDouble()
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
    public void SplitStringToEnumAndGuid()
    {
        Assert.Equal(
            expected: [DayOfWeek.Monday, DayOfWeek.Friday],
            actual: "Monday, friday".Split<DayOfWeek>(','));

        var guid = Guid.NewGuid();

        Assert.Equal(
            expected: guid,
            actual: guid.ToString().Split<Guid>(',').Single());
    }

    [Fact]
    public void SplitStringToMultiNullableLong()
    {
        Assert.Equal(
            expected: [4, 5],
            actual: "4,5".Split<long?>(","));
    }

    [Fact]
    public void SplitStringToNullableLongWithEmptyDelimiter()
    {
        Assert.Empty("3".Split<long?>(default(string), true));
    }

    [Fact]
    public void SplitStringToSingleNullableLong()
    {
        Assert.Equal(
            expected: (long?)3,
            actual: "3".Split<long?>(",").Single());
    }

    [Fact]
    public void SplitStringWithPipe()
    {
        Assert.Equal(
            expected: "45",
            actual: "45".Split<string>(@"\|").Single());

        Assert.Equal(
            expected: ["4", "5"],
            actual: @"4|5".Split<string>(@"\|"));
    }

    [Fact]
    public void SplitWithCharDelimiterToInt()
    {
        Assert.Equal(
            expected: [1, 2, 3],
            actual: "1,2,3".Split<int>(','));
    }

    [Fact]
    public void SplitWithCharDelimiterToString()
    {
        Assert.Equal(
            expected: ["1", "2", "3"],
            actual: "1,2,3".Split<string>(','));
    }

    [Theory]
    [InlineData('.')]
    [InlineData('|')]
    [InlineData('(')]
    [InlineData('*')]
    [InlineData('+')]
    [InlineData('\\')]
    [InlineData('^')]
    public void SplitWithCharDelimiterWithRegexSpecialCharacter(char delimiter)
    {
        var text = $"a{delimiter}b{delimiter}c";

        Assert.Equal(
            expected: ["a", "b", "c"],
            actual: text.Split<string>(delimiter));
    }

    [Fact]
    public void SplitWithEmptyCharDelimiterToInt()
    {
        Assert.Empty("1,2;3".Split<int>(default(char)));
    }

    [Fact]
    public void SplitWithEmptyCharDelimiterToString()
    {
        Assert.Single("1,2;3".Split<string>(default(char)));
    }

    [Fact]
    public void SplitWithEmptyStringDelimiterToInt()
    {
        Assert.Empty("1,2;3".Split<int>(default(string)));
        Assert.Empty("1,2;3".Split<int>(string.Empty));
    }

    [Fact]
    public void SplitWithEmptyStringDelimiterToString()
    {
        Assert.Single("1,2;3".Split<string>(default(string)));
        Assert.Single("1,2;3".Split<string>(string.Empty));
    }

    [Fact]
    public void SplitWithExcludeEmpties()
    {
        Assert.Equal(
            expected: ["1", string.Empty, "3"],
            actual: "1,,3".Split<string>(',', false));

        Assert.Equal(
            expected: ["1", "3"],
            actual: "1,,3".Split<string>(',', true));
    }

    [Fact]
    public void SplitWithStringDelimiterToInt()
    {
        Assert.Equal(
            expected: [1, 2, 3],
            actual: "1,2;3".Split<int>("[,;]"));
    }

    [Fact]
    public void SplitWithStringDelimiterToString()
    {
        Assert.Equal(
            expected: ["1", "2", "3"],
            actual: "1,2;3".Split<string>("[,;]"));
    }

    #endregion Public Methods
}
