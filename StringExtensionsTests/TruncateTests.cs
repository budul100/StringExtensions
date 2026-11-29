using System;
using StringExtensions;
using Xunit;

namespace StringExtensionsTests;

public class TruncateTests
{
    #region Public Methods

    [Fact]
    public void TruncateNull()
    {
        Assert.Null(((string?)null).Truncate(5));

        Assert.Null(((string?)null).Truncate(
            maxLength: 5,
            extension: "..."));
    }

    [Fact]
    public void TruncateWithEnoughLength()
    {
        var text = "Ulm Hbf";
        var result = text.Truncate(20);

        Assert.Equal(
            expected: text,
            actual: result);
    }

    [Fact]
    public void TruncateWithExtensionAndEnoughLength()
    {
        var result = "Ulm Hbf".Truncate(
            maxLength: 5,
            extension: "...");

        Assert.Equal(
            expected: "Ul...",
            actual: result);
    }

    [Fact]
    public void TruncateWithExtensionAndExactLength()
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
    public void TruncateWithExtensionAndNotEnoughLength()
    {
        var result = "Ulm Hbf".Truncate(
            maxLength: 2,
            extension: "...");

        Assert.Equal(
            expected: "...",
            actual: result);
    }

    [Fact]
    public void TruncateWithInvalidArguments()
    {
        Assert.Throws<ArgumentException>(() => "Ulm Hbf".Truncate(0));

        Assert.Throws<ArgumentException>(() => "Ulm Hbf".Truncate(
            maxLength: 5,
            extension: " "));
    }

    [Fact]
    public void TruncateWithoutShrink()
    {
        var result = "Ulm Hbf".Truncate(5);

        Assert.Equal(
            expected: "Ulm H",
            actual: result);
    }

    [Fact]
    public void TruncateWithShrink()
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
