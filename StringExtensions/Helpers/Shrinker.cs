using System;
using System.Linq;
using System.Text.RegularExpressions;
using StringExtensions.Models;

namespace StringExtensions.Helpers;

internal static partial class Shrinker
{
    #region Private Fields

    private const string ShrinkRemovePattern = @"(?<!\b[aeiuoáăâäàāąåãæéĕěêëėèēęíĭîïìīįĩóŏôöòōøõőůúŭûüűùūųũ]*)[aeiouáăâäàāąåãæéĕěêëėèēęíĭîïìīįĩóŏôöòōøõőůúŭûüűùūųũ]|\s|\<\>";
    private const string ShrinkSplitAtPattern = @"[_\W]";

    #endregion Private Fields

    #region Public Methods

    public static string GetShrinked(this string? value, int maxLength, bool leaveWhitespaces = false,
        bool toCamelCases = false)
    {
        var parts = GetParts(
            value: value,
            maxLength: maxLength,
            leaveWhitespaces: leaveWhitespaces);

        SetShrinkeds(
            parts: parts,
            maxLength: maxLength,
            toCamelCases: toCamelCases);

        var result = string.Concat(parts.Select(p => p.Shrinked));

        return result;
    }

    #endregion Public Methods

    #region Private Methods

    private static Part[] GetParts(string? value, int maxLength, bool leaveWhitespaces)
    {
        var input = value?.Trim();

        var result = Array.Empty<Part>();

        if (!input.IsEmpty()
            && (!leaveWhitespaces || maxLength == 0 || input.Length > maxLength))
        {
            result = ShrinkSplitAtRegex().Split(input)
                .Select(p => p.Trim())
                .Where(p => !p.IsEmpty())
                .Select((p, index) => new Part
                {
                    Given = p,
                    Index = index,
                }).ToArray();
        }

        return result;
    }

    private static void SetShrinkeds(Part[] parts, int maxLength, bool toCamelCases)
    {
        var givenLength = (double)parts.Sum(p => p.Given.Length);
        var shrinkedLength = maxLength;

        // Materialized once, otherwise the ordering would be evaluated again for every part
        var orderedParts = parts
            .Where(p => !p.Given.IsEmpty())
            .OrderBy(p => p.Index == 0)
            .ThenBy(p => p.Given.Length).ToArray();

        for (var position = 0; position < orderedParts.Length; position++)
        {
            var orderedPart = orderedParts[position];

            orderedPart.Shrinked = ShrinkRemoveRegex().Replace(
                input: orderedPart.Given.Trim(),
                replacement: string.Empty);

            // A maximum length of 0 means that the length is not limited
            if (maxLength > 0)
            {
                var partLength = position < orderedParts.Length - 1
                    ? (int)Math.Floor(orderedPart.Given.Length / givenLength * shrinkedLength)
                    : shrinkedLength;

                if (orderedPart.Shrinked.Length > partLength)
                {
                    orderedPart.Shrinked = orderedPart.Shrinked[..partLength];
                }
            }

            if (toCamelCases
                && orderedPart.Index > 0
                && orderedPart.Shrinked.Length > 0)
            {
                orderedPart.Shrinked = orderedPart.Shrinked.ToCamelCases();
            }

            givenLength -= orderedPart.Given.Length;
            shrinkedLength -= orderedPart.Shrinked.Length;
        }
    }

    // CultureInvariant avoids culture specific case mappings, e.g. i/İ in tr-TR
    [GeneratedRegex(ShrinkRemovePattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ShrinkRemoveRegex();

    [GeneratedRegex(ShrinkSplitAtPattern, RegexOptions.CultureInvariant)]
    private static partial Regex ShrinkSplitAtRegex();

    #endregion Private Methods
}
