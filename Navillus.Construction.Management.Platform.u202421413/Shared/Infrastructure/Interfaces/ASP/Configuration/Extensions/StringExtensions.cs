using System.Text.RegularExpressions;

namespace Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
/// String extensions for kebab-case route formatting.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static partial class StringExtensions
{
    public static string ToKebabCase(this string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        return KebabCaseRegex().Replace(text, "-$1").Trim().ToLower();
    }

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", RegexOptions.Compiled)]
    private static partial Regex KebabCaseRegex();
}
