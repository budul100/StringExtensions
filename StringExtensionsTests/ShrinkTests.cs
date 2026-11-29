using System;
using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class ShrinkTests
{
    #region Public Methods

    [Fact]
    public void Shrink_MaxLength_ShrinksLevelByLevel()
    {
        var result = "Banovce nad Bebravou".Shrink(8);

        Assert.Equal(
            expected: "BnvcnBbr",
            actual: result);
    }

    [Fact]
    public void Shrink_NegativeMaxLength_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => "Ulm Hbf".Shrink(-1));
    }

    [Fact]
    public void Shrink_ToCamelCases_ReturnsCamelCasedText()
    {
        var result = "Banovce nad Bebravou".Shrink(
            maxLength: 8,
            toCamelCases: true);

        Assert.Equal(
            expected: "BnvcNBbr",
            actual: result);
    }

    [Fact]
    public void Shrink_VowelAtWordBegin_ReturnsExpectedText()
    {
        var result = "Ianka pri Nitre".Shrink(8);

        Assert.Equal(
            expected: "IankpNtr",
            actual: result);
    }

    [Fact]
    public void Shrink_VowelInsideWord_ReturnsExpectedText()
    {
        var result = "Medzibrodie nad Oravou".Shrink(8);

        Assert.Equal(
            expected: "MdzbrnOr",
            actual: result);
    }

    [Fact]
    public void Shrink_Whitespace_RemovesWhitespace()
    {
        var result = "Ulm Hbf".Shrink(10);

        Assert.DoesNotContain(
            expectedSubstring: " ",
            actualString: result);
    }

    [Fact]
    public void Shrink_WithoutMaxLength_RemovesWhitespaceAndVowels()
    {
        Assert.Equal(
            expected: "UlmHbf",
            actual: "Ulm Hbf".Shrink());

        Assert.Equal(
            expected: "BnvcndBbrv",
            actual: "Banovce nad Bebravou".Shrink());
    }

    #endregion Public Methods
}
