# StringExtensions

[![NuGet](https://img.shields.io/nuget/v/budul.StringExtensions.svg)](https://www.nuget.org/packages/budul.StringExtensions) [![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Multiple extension methods to adjust or manipulate strings.

## Installation

```powershell
dotnet add package budul.StringExtensions
```

Targets `net10.0`.
Nullable reference types are enabled.

```csharp
using StringExtensions;
```

## Methods

| Method | Description |
|---|---|
| `Add(value, delimiter = ",")` | Appends the trimmed value, separated by the delimiter. Empty values are ignored. |
| `AddOnce(value, delimiter = ",")` | Like `Add`, but only if the value is not yet an entry of the delimited string. |
| `GetCommon()` | Longest substring shared by all non-empty strings of a sequence. Candidates start at the beginning of a word. |
| `IsAllDigits()` | `true` if the string consists of ASCII digits only. |
| `IsConsecutiveDigits()` | `true` if the string contains digits and they are not interrupted by other characters. |
| `IsEmpty()` | `true` for `null`, empty and whitespace strings. |
| `IsEqualOrEmpty(other)` | `true` if one of both is empty or both are equal. |
| `Join(delimiter = ",")` / `Extensions.Join(delimiter, params values)` | Joins the trimmed, non-empty values. |
| `RemoveAccents()` | Removes diacritics by Unicode normalization, e.g. `ü` becomes `u`. |
| `Repeat(count)` | Repeats the string `count` times. |
| `Shrink(maxLength = 0, toCamelCases = false)` | Shortens a string by removing whitespaces and inner vowels, fitting it into `maxLength` (`0` means unlimited). |
| `Split<T>(delimiters, excludeEmpties = false, provider = null)` | Splits by a regular expression and converts the entries to `T`. |
| `Split<T>(delimiter, excludeEmpties = false, provider = null)` | Same for a single plain character (not interpreted as regular expression). |
| `Split(length)` | Splits into chunks of the given length. |
| `SplitLines(excludeEmpties = false)` | Splits at `\r\n`, `\r` and `\n`. |
| `ToCamelCases()` | First character upper case, all others lower case. |
| `ToStandardChars()` | Replaces special letters by their basic Latin counterpart, e.g. `Ð` becomes `D`. |
| `Truncate(maxLength, extension)` | Cuts the string to `maxLength` including the extension, e.g. `...`. |
| `Truncate(maxLength, shrinkIfNecessary = false)` | Cuts the string to `maxLength`, optionally shrinking it first. |

## Examples

```csharp
"a".Add("b");                                   // "a,b"
"a,b".AddOnce("b");                             // "a,b"
"abc,d".AddOnce("ab");                          // "abc,d,ab"

new[] { "AB1", "AB2" }.GetCommon();             // "AB"

"1a".IsConsecutiveDigits();                     // true
"1ab1".IsConsecutiveDigits();                   // false

"Zürich".RemoveAccents();                       // "Zurich"
"Ðorf".ToStandardChars();                       // "Dorf"
"ABCDEF".ToCamelCases();                        // "Abcdef"

"Banovce nad Bebravou".Shrink(8);               // "BnvcnBbr"
"Banovce nad Bebravou".Shrink(8, true);         // "BnvcNBbr"

"1,2;3".Split<int>("[,;]");                     // 1, 2, 3
"4|5".Split<string>('|');                       // "4", "5"
"1,5;2,5".Split<double>(";", provider: CultureInfo.GetCultureInfo("de-DE"));  // 1.5, 2.5
"0000".Split(2);                                // "00", "00"

"Ulm Hbf".Truncate(5, "...");                   // "Ul..."
"Ulm Hbf".Truncate(5);                          // "Ulm H"
"Ulm Hbf".Truncate(5, shrinkIfNecessary: true); // shortened without whitespaces
```

## Notes

* `Split<T>` converts with the invariant culture unless a format provider is given. Besides all `IConvertible` types, enums and `Guid` are supported. The result is evaluated eagerly.
* The string delimiter overload of `Split<T>` expects a regular expression, the `char` overload does not.

## Migration to 2.0

* Only `net10.0` is supported, `netstandard2.0`, `netstandard2.1` and `netcoreapp3.1` were dropped.
* `Split<T>` parses with the invariant culture instead of the current culture. A `char` delimiter is no longer interpreted as regular expression.
* `SplitLines` keeps empty lines unless `excludeEmpties` is set.
* `AddOnce` compares whole entries instead of substrings and never returns `null`.
* `IsAllDigits` accepts ASCII digits only. `IsConsecutiveDigits` also detects gaps of more than one character.
* `Shrink()` without a maximum length no longer returns an empty string. A negative maximum length throws.
* `Truncate(maxLength, extension)` leaves strings untouched that fit into `maxLength`.
* `ToStandardChars` maps `Ð`/`ð` to `D`/`d` (formerly `E`/`e`).

## Build and test

```powershell
dotnet build
dotnet test
```

The tests use xUnit.net v3 on Microsoft.Testing.Platform, the runner is configured in `global.json`. The culture-specific tests need ICU culture data, so `InvariantGlobalization` must not be enabled (relevant for minimal Linux containers).

## License

MIT, see [LICENSE](LICENSE).
