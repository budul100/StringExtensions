using System;
using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class ShrinkTests
{
    #region Public Methods

    [Fact]
    public void LevelLengthes()
    {
        var result = "Banovce nad Bebravou".Shrink(8);

        Assert.Equal(
            expected: "BnvcnBbr",
            actual: result);
    }

    [Fact]
    public void NegativeMaxLength()
    {
        Assert.Throws<ArgumentException>(() => "Ulm Hbf".Shrink(-1));
    }

    [Fact]
    public void ShrinkWhitespace()
    {
        var result = "Ulm Hbf".Shrink(10);

        Assert.DoesNotContain(
            expectedSubstring: " ",
            actualString: result);
    }

    [Fact]
    public void ToCamelCases()
    {
        var result = "Banovce nad Bebravou".Shrink(
            maxLength: 8,
            toCamelCases: true);

        Assert.Equal(
            expected: "BnvcNBbr",
            actual: result);
    }

    [Fact]
    public void VowelAtBegin()
    {
        var result = "Ianka pri Nitre".Shrink(8);

        Assert.Equal(
            expected: "IankpNtr",
            actual: result);
    }

    [Fact]
    public void VowelAtInner()
    {
        var result = "Medzibrodie nad Oravou".Shrink(8);

        Assert.Equal(
            expected: "MdzbrnOr",
            actual: result);
    }

    [Fact]
    public void WithoutMaxLength()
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
