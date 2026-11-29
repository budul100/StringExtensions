using System;
using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class TruncateTests
{
    #region Public Methods

    [Fact]
    public void Truncate_EnoughLength_ReturnsUnchanged()
    {
        var text = "Ulm Hbf";
        var result = text.Truncate(20);

        Assert.Equal(
            expected: text,
            actual: result);
    }

    [Fact]
    public void Truncate_ExtensionAndEnoughLength_ReturnsUnchanged()
    {
        var result = "Ulm Hbf".Truncate(
            maxLength: 5,
            extension: "...");

        Assert.Equal(
            expected: "Ul...",
            actual: result);
    }

    [Fact]
    public void Truncate_ExtensionAndExactLength_ReturnsUnchanged()
    {
        // The text fits into the maximum length, so the extension must not be applied
        var text = "Ulm Hbf";

        var result = text.Truncate(
            maxLength: text.Length,
            extension: "...");

        Assert.Equal(
            expected: text,
            actual: result);
    }

    [Fact]
    public void Truncate_ExtensionAndNotEnoughLength_AppendsExtension()
    {
        var result = "Ulm Hbf".Truncate(
            maxLength: 2,
            extension: "...");

        Assert.Equal(
            expected: "...",
            actual: result);
    }

    [Fact]
    public void Truncate_InvalidArguments_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => "Ulm Hbf".Truncate(0));

        Assert.Throws<ArgumentException>(() => "Ulm Hbf".Truncate(
            maxLength: 5,
            extension: " "));
    }

    [Fact]
    public void Truncate_Null_ReturnsNull()
    {
        Assert.Null(((string?)null).Truncate(5));

        Assert.Null(((string?)null).Truncate(
            maxLength: 5,
            extension: "..."));
    }

    [Fact]
    public void Truncate_WithoutShrink_CutsAtMaxLength()
    {
        var result = "Ulm Hbf".Truncate(5);

        Assert.Equal(
            expected: "Ulm H",
            actual: result);
    }

    [Fact]
    public void Truncate_WithShrink_ShrinksBeforeCutting()
    {
        var result = "Ulm Hbf".Truncate(
            maxLength: 5,
            shrinkIfNecessary: true);

        Assert.DoesNotContain(
            expectedSubstring: " ",
            actualString: result);
    }

    #endregion Public Methods
}
