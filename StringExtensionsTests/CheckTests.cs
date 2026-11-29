using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class CheckTests
{
    #region Public Methods

    [Theory]
    [InlineData("a1", false)]
    [InlineData("aaa", false)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData(null, false)]
    [InlineData("111", true)]
    [InlineData("١٢٣", false)] // Arabic-Indic digits are no ASCII digits
    public void IsAllDigits_Value_ReturnsExpected(string? value, bool expected)
    {
        Assert.Equal(
            expected: expected,
            actual: value.IsAllDigits());
    }

    [Theory]
    [InlineData("1a1", false)]
    [InlineData("1ab1", false)]
    [InlineData("1a b2", false)]
    [InlineData("aaa", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("111", true)]
    [InlineData("1a", true)]
    [InlineData("a1", true)]
    [InlineData("ab12cd", true)]
    public void IsConsecutiveDigits_Value_ReturnsExpected(string? value, bool expected)
    {
        Assert.Equal(
            expected: expected,
            actual: value.IsConsecutiveDigits());
    }

    [Theory]
    [InlineData(null, "a", true)]
    [InlineData("a", null, true)]
    [InlineData(" ", "a", true)]
    [InlineData("a", "a", true)]
    [InlineData("a", "b", false)]
    public void IsEqualOrEmpty_Values_ReturnsExpected(string? current, string? other, bool expected)
    {
        Assert.Equal(
            expected: expected,
            actual: current.IsEqualOrEmpty(other));
    }

    #endregion Public Methods
}
