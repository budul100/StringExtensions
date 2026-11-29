using System.Collections.Generic;
using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class MultipleTests
{
    #region Public Methods

    [Theory]
    [InlineData(null, "test", "test")]
    [InlineData(null, null, "")]
    [InlineData("a,b", "b", "a,b")]
    [InlineData("a,b", "c", "a,b,c")]
    [InlineData("abc,d", "ab", "abc,d,ab")]
    [InlineData("a, b", " b ", "a, b")]
    [InlineData("abc", " ", "abc")]
    public void AddOnce_GivenAndValue_AddsValueOnlyOnce(string? given, string? value, string expected)
    {
        Assert.Equal(
            expected: expected,
            actual: given.AddOnce(value));
    }

    [Fact]
    public void AddOnce_LineBreakDelimiter_AddsValueOnlyOnce()
    {
        var result = "a\nb".AddOnce(
            value: "c",
            delimiter: "\n");

        Assert.Equal(
            expected: "a\nb\nc",
            actual: result);
    }

    [Theory]
    [InlineData("a", "b", "a,b")]
    [InlineData(null, "b", "b")]
    [InlineData("a", " ", "a")]
    [InlineData("a", null, "a")]
    [InlineData(null, null, "")]
    public void Add_GivenAndValue_ReturnsJoinedValue(string? given, string? value, string expected)
    {
        Assert.Equal(
            expected: expected,
            actual: given.Add(value));
    }

    [Fact]
    public void GetCommon_DuplicatedSubStrings_ReturnsNull()
    {
        var list = new string[]
        {
            "aa aa",
            "xyz",
        };

        Assert.Null(list.GetCommon());
    }

    [Fact]
    public void GetCommon_FullDifference_ReturnsNull()
    {
        var list = new string?[]
        {
            "AHausen",
            "BHausen",
            "",
        };

        Assert.Null(list.GetCommon());
    }

    [Fact]
    public void GetCommon_InnerDifference_ReturnsNull()
    {
        var list = new string[]
        {
            "AHAUSEN",
            "BHAUSEN",
        };

        Assert.Null(list.GetCommon());
    }

    [Fact]
    public void GetCommon_NullValues_ReturnsNull()
    {
        Assert.Null(((IEnumerable<string>?)null).GetCommon());
    }

    [Fact]
    public void GetCommon_NumberAtEnd_ReturnsPrefix()
    {
        var list = new string[]
        {
            "AB1",
            "AB2",
        };

        Assert.Equal(
            expected: "AB",
            actual: list.GetCommon());
    }

    [Fact]
    public void GetCommon_NumberAtFront_ReturnsNull()
    {
        var list = new string[]
        {
            "1AB",
            "2AB",
        };

        Assert.Null(list.GetCommon());
    }

    [Fact]
    public void GetCommon_PartDifference_ReturnsCommonPart()
    {
        var list = new string?[]
        {
            "To Commondays",
            "Mon Commonday_",
            "",
            string.Empty,
            default,
            "Tues Commonda",
            "Wednes Common_day",
        };

        Assert.Equal(
            expected: "Common",
            actual: list.GetCommon());
    }

    [Fact]
    public void GetCommon_SameValues_ReturnsValue()
    {
        var list = new string[]
        {
            "AB",
            "AB",
        };

        Assert.Equal(
            expected: "AB",
            actual: list.GetCommon());
    }

    [Fact]
    public void Join_Enumerable_ReturnsJoinedText()
    {
        var values = new string?[] { "a", " ", null, " b " };

        Assert.Equal(
            expected: "a;b",
            actual: values.Join(";"));

        Assert.Equal(
            expected: string.Empty,
            actual: ((IEnumerable<string>?)null).Join());
    }

    [Fact]
    public void Join_Params_ReturnsJoinedText()
    {
        Assert.Equal(
            expected: "a,b",
            actual: Extensions.Join(",", "a", " ", null, "b"));

        Assert.Equal(
            expected: string.Empty,
            actual: Extensions.Join());
    }

    [Theory]
    [InlineData("ab", 3, "ababab")]
    [InlineData("a", 3, "aaa")]
    [InlineData("ab", 0, "")]
    [InlineData("ab", -1, "")]
    [InlineData(null, 3, "")]
    public void Repeat_ValueAndCount_ReturnsRepeatedText(string? value, int count, string expected)
    {
        Assert.Equal(
            expected: expected,
            actual: value.Repeat(count));
    }

    #endregion Public Methods
}
