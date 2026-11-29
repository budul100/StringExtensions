using System;
using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using StringExtensions.Helpers;

namespace StringExtensions;

public static partial class Extensions
{
    #region Fields

    private const int CommonLengthMin = 1;
    private const string NewLineSeparators = @"\r\n|\r|\n";

    // Needs to be declared before standardCharSearch since static fields are initialized in textual order
    private static readonly FrozenDictionary<char, char> standardChars = new Dictionary<char, char>
    {
        { 'Á', 'A' },
        { 'Ă', 'A' },
        { 'Â', 'A' },
        { 'Ä', 'A' },
        { 'À', 'A' },
        { 'Ā', 'A' },
        { 'Ą', 'A' },
        { 'Å', 'A' },
        { 'Ã', 'A' },
        { 'Æ', 'A' },
        { 'Ć', 'C' },
        { 'Č', 'C' },
        { 'Ç', 'C' },
        { 'Ĉ', 'C' },
        { 'Ċ', 'C' },
        { 'Ď', 'D' },
        { 'Đ', 'D' },
        { 'É', 'E' },
        { 'Ĕ', 'E' },
        { 'Ě', 'E' },
        { 'Ê', 'E' },
        { 'Ë', 'E' },
        { 'Ė', 'E' },
        { 'È', 'E' },
        { 'Ē', 'E' },
        { 'Ę', 'E' },
        { 'Ŋ', 'N' },
        { 'Ð', 'D' },
        { 'Ğ', 'G' },
        { 'Ģ', 'G' },
        { 'Ĝ', 'G' },
        { 'Ġ', 'G' },
        { 'Ĥ', 'H' },
        { 'Ħ', 'H' },
        { 'Í', 'I' },
        { 'Ĭ', 'I' },
        { 'Î', 'I' },
        { 'Ï', 'I' },
        { 'İ', 'I' },
        { 'Ì', 'I' },
        { 'Ī', 'I' },
        { 'Į', 'I' },
        { 'Ĩ', 'I' },
        { 'Ĵ', 'J' },
        { 'Ķ', 'K' },
        { 'Ĺ', 'L' },
        { 'Ľ', 'L' },
        { 'Ļ', 'L' },
        { 'Ŀ', 'L' },
        { 'Ł', 'L' },
        { 'Ĳ', 'I' },
        { 'Œ', 'O' },
        { 'Ń', 'N' },
        { 'Ň', 'N' },
        { 'Ņ', 'N' },
        { 'Ñ', 'N' },
        { 'Ó', 'O' },
        { 'Ŏ', 'O' },
        { 'Ô', 'O' },
        { 'Ö', 'O' },
        { 'Ò', 'O' },
        { 'Ō', 'O' },
        { 'Ø', 'O' },
        { 'Õ', 'O' },
        { 'Ő', 'O' },
        { 'Ŕ', 'R' },
        { 'Ř', 'R' },
        { 'Ŗ', 'R' },
        { 'Ś', 'S' },
        { 'Š', 'S' },
        { 'Ş', 'S' },
        { 'Ŝ', 'S' },
        { 'Ť', 'T' },
        { 'Ţ', 'T' },
        { 'Ŧ', 'T' },
        { 'Þ', 'P' },
        { 'Ů', 'U' },
        { 'Ú', 'U' },
        { 'Ŭ', 'U' },
        { 'Û', 'U' },
        { 'Ü', 'U' },
        { 'Ű', 'U' },
        { 'Ù', 'U' },
        { 'Ū', 'U' },
        { 'Ų', 'U' },
        { 'Ũ', 'U' },
        { 'Ŵ', 'W' },
        { 'Ý', 'Y' },
        { 'Ŷ', 'Y' },
        { 'Ÿ', 'Y' },
        { 'Ź', 'Z' },
        { 'Ž', 'Z' },
        { 'Ż', 'Z' },
        { 'á', 'a' },
        { 'ă', 'a' },
        { 'â', 'a' },
        { 'ä', 'a' },
        { 'à', 'a' },
        { 'ā', 'a' },
        { 'ą', 'a' },
        { 'å', 'a' },
        { 'ã', 'a' },
        { 'æ', 'a' },
        { 'ć', 'c' },
        { 'č', 'c' },
        { 'ç', 'c' },
        { 'ĉ', 'c' },
        { 'ċ', 'c' },
        { 'ď', 'd' },
        { 'đ', 'd' },
        { 'ı', 'i' },
        { 'é', 'e' },
        { 'ĕ', 'e' },
        { 'ě', 'e' },
        { 'ê', 'e' },
        { 'ë', 'e' },
        { 'ė', 'e' },
        { 'è', 'e' },
        { 'ē', 'e' },
        { 'ę', 'e' },
        { 'ŋ', 'n' },
        { 'ð', 'd' },
        { 'ğ', 'g' },
        { 'ģ', 'g' },
        { 'ĝ', 'g' },
        { 'ġ', 'g' },
        { 'ĥ', 'h' },
        { 'ħ', 'h' },
        { 'í', 'i' },
        { 'ĭ', 'i' },
        { 'î', 'i' },
        { 'ï', 'i' },
        { 'ì', 'i' },
        { 'ī', 'i' },
        { 'į', 'i' },
        { 'ĩ', 'i' },
        { 'ĵ', 'j' },
        { 'ķ', 'k' },
        { 'ĸ', 'k' },
        { 'ĺ', 'l' },
        { 'ľ', 'l' },
        { 'ļ', 'l' },
        { 'ŀ', 'l' },
        { 'ł', 'l' },
        { 'ĳ', 'i' },
        { 'œ', 'o' },
        { 'ſ', 's' },
        { 'ń', 'n' },
        { 'ň', 'n' },
        { 'ņ', 'n' },
        { 'ŉ', 'n' },
        { 'ñ', 'n' },
        { 'ó', 'o' },
        { 'ŏ', 'o' },
        { 'ô', 'o' },
        { 'ö', 'o' },
        { 'ò', 'o' },
        { 'ō', 'o' },
        { 'ø', 'o' },
        { 'õ', 'o' },
        { 'ő', 'o' },
        { 'ŕ', 'r' },
        { 'ř', 'r' },
        { 'ŗ', 'r' },
        { 'ś', 's' },
        { 'š', 's' },
        { 'ş', 's' },
        { 'ŝ', 's' },
        { 'ß', 's' },
        { 'ť', 't' },
        { 'ţ', 't' },
        { 'ŧ', 't' },
        { 'þ', 'p' },
        { 'ů', 'u' },
        { 'ú', 'u' },
        { 'ŭ', 'u' },
        { 'û', 'u' },
        { 'ü', 'u' },
        { 'ű', 'u' },
        { 'ù', 'u' },
        { 'ū', 'u' },
        { 'ų', 'u' },
        { 'ũ', 'u' },
        { 'ŵ', 'w' },
        { 'ý', 'y' },
        { 'ŷ', 'y' },
        { 'ÿ', 'y' },
        { 'ź', 'z' },
        { 'ž', 'z' },
        { 'ż', 'z' },
    }.ToFrozenDictionary();

    private static readonly SearchValues<char> standardCharSearch = SearchValues.Create(standardChars.Keys.AsSpan());

    #endregion Fields

    #region Public Methods

    public static string Add(this string? given, string? value, string? delimiter = ",")
    {
        var result = new StringBuilder(given);

        result.AppendEntry(
            value: value,
            delimiter: delimiter);

        return result.ToString();
    }

    public static string AddOnce(this string? given, string? value, string? delimiter = ",")
    {
        var result = given ?? string.Empty;

        var current = value?.Trim();

        if (!current.IsEmpty())
        {
            if (given.IsEmpty())
            {
                result = current;
            }
            else if (!given.ContainsEntry(
                entry: current,
                delimiter: delimiter))
            {
                result = given.Add(
                    value: value,
                    delimiter: delimiter);
            }
        }

        return result;
    }

    public static string? GetCommon(this IEnumerable<string?>? values)
    {
        string? result = null;

        var relevants = values?
            .OfType<string>()
            .Where(v => !v.IsEmpty()).Distinct()
            .OrderBy(v => v.Length).ToArray();

        if (relevants is { Length: > 0 })
        {
            if (relevants.Length > 1)
            {
                // Only the shortest value needs to be the source of the candidates
                var commons = relevants[0].GetSubStrings().ToHashSet();

                for (var index = 1; index < relevants.Length && commons.Count > 0; index++)
                {
                    commons.IntersectWith(relevants[index].GetSubStrings());
                }

                result = relevants[0].GetSubStrings()
                    .Where(commons.Contains)
                    .MaxBy(s => s.Length);
            }
            else
            {
                result = relevants[0];
            }
        }

        return result;
    }

    public static bool IsAllDigits(this string? value)
    {
        var result = false;

        if (!value.IsEmpty())
        {
            result = value.AsSpan().IndexOfAnyExceptInRange('0', '9') < 0;
        }

        return result;
    }

    public static bool IsConsecutiveDigits(this string? value)
    {
        var result = false;

        if (!value.IsEmpty())
        {
            result = value.AsSpan().IndexOfAnyInRange('0', '9') >= 0
                && !NonConsecutiveNumberRegex().IsMatch(value);
        }

        return result;
    }

    public static bool IsEmpty([NotNullWhen(false)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static bool IsEqualOrEmpty(this string? current, string? other)
    {
        var result = current.IsEmpty()
            || other.IsEmpty()
            || current == other;

        return result;
    }

    public static string Join(string? delimiter = ",", params ReadOnlySpan<string?> values)
    {
        var result = new StringBuilder();

        foreach (var value in values)
        {
            result.AppendEntry(
                value: value,
                delimiter: delimiter);
        }

        return result.ToString();
    }

    public static string Join(this IEnumerable<string?>? values, string? delimiter = ",")
    {
        var result = new StringBuilder();

        if (values != null)
        {
            foreach (var value in values)
            {
                result.AppendEntry(
                    value: value,
                    delimiter: delimiter);
            }
        }

        return result.ToString();
    }

    [return: NotNullIfNotNull(nameof(value))]
    public static string? RemoveAccents(this string? value)
    {
        var result = value;

        // Pure ASCII strings do not contain any accents
        if (!value.IsEmpty()
            && !Ascii.IsValid(value))
        {
            var normalized = value.Normalize(NormalizationForm.FormD);

            var conversion = new StringBuilder(normalized.Length);

            foreach (var character in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                {
                    conversion.Append(character);
                }
            }

            result = conversion.ToString();
        }

        return result;
    }

    public static string Repeat(this string? value, int count)
    {
        var result = new StringBuilder();

        if (count > 0)
        {
            result.Insert(
                index: 0,
                value: value,
                count: count);
        }

        return result.ToString();
    }

    public static string Shrink(this string? value, int maxLength = 0, bool toCamelCases = false)
    {
        if (maxLength < 0)
        {
            throw new ArgumentException(
                message: "The maximum length must not be negative.",
                paramName: nameof(maxLength));
        }

        var result = value.GetShrinked(
            maxLength: maxLength,
            toCamelCases: toCamelCases);

        return result;
    }

    /// <summary>
    /// Splits the string by a regular expression pattern. Values are converted using
    /// the given format provider (invariant culture if omitted). The result is evaluated eagerly.
    /// </summary>
    public static IEnumerable<T> Split<T>(this string? value, string? delimiters, bool excludeEmpties = false,
        IFormatProvider? provider = null)
    {
        IEnumerable<T> result = [];

        if (!value.IsEmpty())
        {
            // Do not use IsEmpty for the delimiters since it can be whitespace, e.g. a line break
            if (string.IsNullOrEmpty(delimiters))
            {
                if (typeof(T) == typeof(string))
                {
                    result =
                    [
                        value.ConvertTo<T>(provider ?? CultureInfo.InvariantCulture),
                    ];
                }
            }
            else
            {
                var formatProvider = provider ?? CultureInfo.InvariantCulture;

                result = Regex.Split(
                    input: value,
                    pattern: delimiters,
                    options: RegexOptions.CultureInvariant)
                    .Where(v => !excludeEmpties || !v.IsEmpty())
                    .Select(v => v.Trim().ConvertTo<T>(formatProvider)).ToArray();
            }
        }

        return result;
    }

    public static IEnumerable<T> Split<T>(this string? value, char delimiter, bool excludeEmpties = false,
        IFormatProvider? provider = null)
    {
        // The delimiter is a plain character, so it must not be interpreted as regular expression
        var delimiters = delimiter != default
            ? Regex.Escape(delimiter.ToString())
            : null;

        var result = value.Split<T>(
            delimiters: delimiters,
            excludeEmpties: excludeEmpties,
            provider: provider);

        return result;
    }

    public static IEnumerable<string> Split(this string? value, int length)
    {
        // The validation is not part of the iterator to throw at call time, not at enumeration time
        if (length <= 0)
        {
            throw new ArgumentException(
                  message: "The length has to be positive.",
                  paramName: nameof(length));
        }

        var result = value.IsEmpty()
            ? []
            : GetSplits(
                value: value,
                length: length);

        return result;
    }

    public static IEnumerable<string> SplitLines(this string? value, bool excludeEmpties = false)
    {
        var result = value.Split<string>(
            delimiters: NewLineSeparators,
            excludeEmpties: excludeEmpties);

        return result;
    }

    [return: NotNullIfNotNull(nameof(value))]
    public static string? ToCamelCases(this string? value)
    {
        var result = value;

        value = value?.Trim();

        if (!value.IsEmpty())
        {
            var first = value[..1].ToUpperInvariant();

            var others = value.Length > 1
                ? value[1..].ToLowerInvariant()
                : string.Empty;

            result = first + others;
        }

        return result;
    }

    [return: NotNullIfNotNull(nameof(value))]
    public static string? ToStandardChars(this string? value)
    {
        var result = value;

        if (!value.IsEmpty())
        {
            var first = value.AsSpan().IndexOfAny(standardCharSearch);

            // Without any replaceable character the very same instance is returned
            if (first >= 0)
            {
                var characters = value.ToCharArray();

                for (var index = first; index < characters.Length; index++)
                {
                    if (standardChars.TryGetValue(characters[index], out var replacement))
                    {
                        characters[index] = replacement;
                    }
                }

                result = new string(characters);
            }
        }

        return result;
    }

    [return: NotNullIfNotNull(nameof(value))]
    public static string? Truncate(this string? value, int maxLength, string extension)
    {
        if (maxLength < 1)
        {
            throw new ArgumentException(
                message: "The maximum length must be greater than 0.",
                paramName: nameof(maxLength));
        }

        if (extension.IsEmpty())
        {
            throw new ArgumentException(
                message: "The truncate extension must be given.",
                paramName: nameof(extension));
        }

        var result = value;

        // The check is done against the given maximum length, not against the reduced one
        if (value != null
            && value.Length > maxLength)
        {
            var length = Math.Max(
                val1: maxLength - extension.Length,
                val2: 0);

            result = value[..length] + extension;
        }

        return result;
    }

    [return: NotNullIfNotNull(nameof(value))]
    public static string? Truncate(this string? value, int maxLength, bool shrinkIfNecessary = false)
    {
        if (maxLength < 1)
        {
            throw new ArgumentException(
                message: "The maximum length must be greater than 0.",
                paramName: nameof(maxLength));
        }

        var result = value;

        if (value != null
            && value.Length > maxLength)
        {
            if (shrinkIfNecessary)
            {
                result = value.GetShrinked(
                    maxLength: maxLength,
                    leaveWhitespaces: true);
            }
            else
            {
                result = value[..maxLength];
            }
        }

        return result;
    }

    #endregion Public Methods

    #region Private Methods

    private static void AppendEntry(this StringBuilder builder, string? value, string? delimiter)
    {
        var current = value?.Trim();

        if (!current.IsEmpty())
        {
            // Do not use IsEmpty for the delimiter since it can be whitespace, e.g. a line break
            if (builder.Length > 0
                && delimiter != null)
            {
                builder.Append(delimiter);
            }

            builder.Append(current);
        }
    }

    private static bool ContainsEntry(this string given, string entry, string? delimiter)
    {
        // Without a delimiter the entries cannot be separated
        var result = string.IsNullOrEmpty(delimiter)
            ? given.Contains(
                value: entry,
                comparisonType: StringComparison.Ordinal)
            : given.Split(
                separator: delimiter,
                options: StringSplitOptions.None)
                .Any(e => string.Equals(
                    a: e.Trim(),
                    b: entry,
                    comparisonType: StringComparison.Ordinal));

        return result;
    }

    private static T ConvertTo<T>(this string input, IFormatProvider provider)
    {
        object? result = default(T);

        if (typeof(T) == typeof(string))
        {
            result = input;
        }
        else if (!input.IsEmpty())
        {
            var type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

            if (type.IsEnum)
            {
                result = Enum.Parse(
                    enumType: type,
                    value: input,
                    ignoreCase: true);
            }
            else if (type == typeof(Guid))
            {
                result = Guid.Parse(input);
            }
            else
            {
                result = System.Convert.ChangeType(
                    value: input,
                    conversionType: type,
                    provider: provider);
            }
        }

        return (T)result!;
    }

    private static IEnumerable<string> GetSplits(string value, int length)
    {
        for (var index = 0; index < value.Length; index += length)
        {
            var currentLength = Math.Min(
                length,
                value.Length - index);

            yield return value.Substring(
                startIndex: index,
                length: currentLength);
        }
    }

    private static IEnumerable<string> GetSubStrings(this string value)
    {
        var startsMatch = StartIndexesRegex().Match(value);

        while (startsMatch.Success)
        {
            for (var length = CommonLengthMin; length < value.Length - startsMatch.Index + 1; length++)
            {
                var result = value.Substring(
                    startIndex: startsMatch.Index,
                    length: length);

                yield return result;
            }

            startsMatch = startsMatch.NextMatch();
        }
    }

    [GeneratedRegex(@"[0-9][^0-9]+[0-9]", RegexOptions.CultureInvariant)]
    private static partial Regex NonConsecutiveNumberRegex();

    [GeneratedRegex(@"(?<=\b)[\S]+", RegexOptions.CultureInvariant)]
    private static partial Regex StartIndexesRegex();

    #endregion Private Methods
}
